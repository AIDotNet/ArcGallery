using System.Buffers.Binary;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>
/// Anti-forgery cryptography for TKCode.Arc contributor cards:
/// - Deterministic canonical payload serialization (zero reflection)
/// - ES256 (ECDSA P-256 + SHA-256) signing on desktop/tools
/// - Pure-C# BigInteger NIST P-256 ECDSA verification (runs identically on Desktop, Browser WebAssembly, Android and NativeAOT)
/// - Crockford Base32 short verification codes (<c>ARC-XXXX-XXXXXX</c>)
/// - PNG <c>iTXt</c> (<c>TKCode-Card-Proof</c>) chunk embedder and extractor
/// </summary>
public static class ContributorCrypto
{
    public const string ProofChunkKeyword = "TKCode-Card-Proof";
    public const string CodePrefix = "ARC";

    private const string CrockfordAlphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
    private static readonly byte[] s_pngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly uint[] s_crcTable = BuildCrcTable();

    // ---- NIST P-256 (secp256r1) curve constants ----
    private static readonly BigInteger s_p = ParseHexUnsigned("ffffffff00000001000000000000000000000000ffffffffffffffffffffffff");
    private static readonly BigInteger s_a = s_p - 3;
    private static readonly BigInteger s_b = ParseHexUnsigned("5ac635d8aa3a93e7b3ebbd55769886bc651d06b0cc53b0f63bce3c3e27d2604b");
    private static readonly BigInteger s_n = ParseHexUnsigned("ffffffff00000000ffffffffffffffffbce6faada7179e84f3b9cac2fc632551");
    private static readonly BigInteger s_gx = ParseHexUnsigned("6b17d1f2e12c4247f8bce6e563a440f277037d812deb33a0f4a13945d898c296");
    private static readonly BigInteger s_gy = ParseHexUnsigned("4fe342e2fe1a7f9b8ee7eb4a7c0f9e162bce33576b315ececbb6406837bf51f5");

    /// <summary>Builds the canonical UTF-8 JSON payload signed by ES256. Official contribution facts and optional
    /// personal note are explicitly separated inside the signed structure.</summary>
    public static string BuildCanonicalPayload(
        int schemaVersion,
        string issuer,
        string repository,
        int cardNo,
        long githubUserId,
        string login,
        string tier,
        ContributorStats stats,
        string firstVersion,
        string firstContributionAt,
        string? authorNote,
        string issuedAt,
        string keyId)
    {
        using var ms = new MemoryStream(512);
        using (var w = new Utf8JsonWriter(ms, new JsonWriterOptions { Indented = false }))
        {
            w.WriteStartObject();
            w.WriteNumber("v", schemaVersion);
            w.WriteString("iss", issuer);
            w.WriteString("repo", repository);
            w.WriteNumber("no", cardNo);
            w.WriteNumber("uid", githubUserId);
            w.WriteString("login", login);
            w.WriteString("tier", tier);
            w.WriteNumber("score", stats.WeightedScore);
            w.WriteNumber("prs", stats.MergedPrs);
            w.WriteNumber("commits", stats.Commits);
            w.WriteNumber("releases", stats.Releases);
            w.WriteNumber("issues", stats.Issues);
            w.WriteString("since", firstVersion);
            w.WriteString("firstAt", firstContributionAt);
            w.WriteString("note", authorNote ?? string.Empty);
            w.WriteString("iat", issuedAt);
            w.WriteString("kid", keyId);
            w.WriteEndObject();
        }

        return Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
    }

    /// <summary>Derives a deterministic 16-hex-character guilloché pattern seed unique to this contributor card.</summary>
    public static string ComputePatternSeed(long githubUserId, int cardNo, string keyId)
    {
        var input = Encoding.UTF8.GetBytes($"tkcode-arc-guilloche:{githubUserId}:{cardNo}:{keyId}");
        var hash = SHA256.HashData(input);
        return Convert.ToHexString(hash.AsSpan(0, 8)).ToLowerInvariant();
    }

    /// <summary>Derives a human-readable Crockford Base32 verification code (<c>ARC-XXXX-XXXXXX</c>) from the ES256 signature.</summary>
    public static string DeriveVerifyCode(int cardNo, string base64UrlSignature)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(base64UrlSignature));
        Span<char> suffix = stackalloc char[6];
        var value = BinaryPrimitives.ReadUInt64BigEndian(hash);
        for (var i = 0; i < 6; i++)
        {
            suffix[i] = CrockfordAlphabet[(int)((value >> (59 - (i * 5))) & 0x1F)];
        }

        return $"{CodePrefix}-{cardNo.ToString("D4", CultureInfo.InvariantCulture)}-{new string(suffix)}";
    }

    /// <summary>Normalizes user-entered verification codes (tolerating whitespace, missing hyphens, and Crockford
    /// confusables <c>O→0</c>, <c>I/L→1</c> strictly after the <c>ARC</c> prefix).</summary>
    public static string NormalizeVerifyCode(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var sb = new StringBuilder(16);
        foreach (var ch in input.Trim().ToUpperInvariant())
        {
            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
            }
        }

        var raw = sb.ToString();
        if (raw.StartsWith(CodePrefix, StringComparison.Ordinal) && raw.Length == CodePrefix.Length + 10)
        {
            Span<char> body = stackalloc char[10];
            for (var i = 0; i < 10; i++)
            {
                var c = raw[CodePrefix.Length + i];
                body[i] = c switch
                {
                    'O' => '0',
                    'I' or 'L' => '1',
                    _ => c,
                };
            }

            return $"{CodePrefix}-{new string(body[..4])}-{new string(body[4..])}";
        }

        return input.Trim().ToUpperInvariant();
    }

    /// <summary>Signs canonical payload bytes with ES256 (ECDSA P-256 + SHA-256, IEEE P1363 64-byte raw format) and
    /// returns base64url. Supported on Desktop/Tools hosts.</summary>
    public static string SignEs256(ECDsa privateKey, string canonicalPayload)
    {
        ArgumentNullException.ThrowIfNull(privateKey);
        var data = Encoding.UTF8.GetBytes(canonicalPayload);
        var sig = privateKey.SignData(data, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
        return Base64UrlEncode(sig);
    }

    /// <summary>Exports the public JWK of a P-256 <see cref="ECDsa"/> key.</summary>
    public static ContributorJwk ExportPublicJwk(ECDsa key, string keyId)
    {
        ArgumentNullException.ThrowIfNull(key);
        var p = key.ExportParameters(includePrivateParameters: false);
        if (p.Q.X is null || p.Q.Y is null)
        {
            throw new InvalidOperationException("ECDSA key is missing public coordinates.");
        }

        return new ContributorJwk(
            Kty: "EC",
            Crv: "P-256",
            Alg: "ES256",
            Use: "sig",
            Kid: keyId,
            X: Base64UrlEncode(Pad32(p.Q.X)),
            Y: Base64UrlEncode(Pad32(p.Q.Y)));
    }

    /// <summary>Verifies an ES256 (ECDSA P-256 + SHA-256, IEEE P1363 64-byte raw) signature using pure-C# BigInteger
    /// elliptic-curve arithmetic. Runs identically on Desktop, Browser WebAssembly, Android and NativeAOT.</summary>
    public static bool VerifyEs256(ContributorJwk publicJwk, string canonicalPayload, string base64UrlSignature)
    {
        if (publicJwk is null || !string.Equals(publicJwk.Kty, "EC", StringComparison.Ordinal)
            || !string.Equals(publicJwk.Crv, "P-256", StringComparison.Ordinal)
            || string.IsNullOrEmpty(canonicalPayload) || string.IsNullOrEmpty(base64UrlSignature))
        {
            return false;
        }

        if (!TryBase64UrlDecode(publicJwk.X, out var qxBytes) || !TryBase64UrlDecode(publicJwk.Y, out var qyBytes)
            || !TryBase64UrlDecode(base64UrlSignature, out var sigBytes)
            || qxBytes.Length != 32 || qyBytes.Length != 32 || sigBytes.Length != 64)
        {
            return false;
        }

        var qx = FromBigEndianUnsigned(qxBytes);
        var qy = FromBigEndianUnsigned(qyBytes);
        if (qx >= s_p || qy >= s_p || !IsOnCurve(qx, qy))
        {
            return false;
        }

        var r = FromBigEndianUnsigned(sigBytes.AsSpan(0, 32));
        var s = FromBigEndianUnsigned(sigBytes.AsSpan(32, 32));
        if (r <= BigInteger.Zero || r >= s_n || s <= BigInteger.Zero || s >= s_n)
        {
            return false;
        }

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(canonicalPayload));
        var z = FromBigEndianUnsigned(hash);

        // n is prime, so s^-1 mod n = s^(n - 2) mod n.
        var w = BigInteger.ModPow(s, s_n - 2, s_n);
        var u1 = (z * w) % s_n;
        var u2 = (r * w) % s_n;

        var g = new JacobianPoint(s_gx, s_gy, BigInteger.One);
        var q = new JacobianPoint(qx, qy, BigInteger.One);
        var sum = PointAdd(ScalarMultiply(g, u1), ScalarMultiply(q, u2));
        if (sum.IsInfinity)
        {
            return false;
        }

        var zInv = BigInteger.ModPow(sum.Z, s_p - 2, s_p);
        var zInv2 = ModP(zInv * zInv);
        var xAffine = ModP(sum.X * zInv2);
        return (xAffine % s_n) == r;
    }

    /// <summary>Verifies a <see cref="ContributorCard"/> against the official JWKS.</summary>
    public static CardVerificationResult VerifyCard(ContributorCard card, ContributorJwks jwks)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(jwks);
        var key = FindKey(jwks, card.KeyId);
        if (key is null)
        {
            return new CardVerificationResult(CardVerificationStatus.UnknownKey, card.VerifyCode, card.KeyId, card, null, $"Unknown key id '{card.KeyId}'.");
        }

        var expectedCode = DeriveVerifyCode(card.CardNo, card.Signature);
        if (!string.Equals(expectedCode, card.VerifyCode, StringComparison.OrdinalIgnoreCase))
        {
            return new CardVerificationResult(CardVerificationStatus.TamperedSignature, card.VerifyCode, card.KeyId, card, null, "Verification code does not match signature digest.");
        }

        var ok = VerifyEs256(key, card.CanonicalPayload, card.Signature);
        return ok
            ? new CardVerificationResult(CardVerificationStatus.Authentic, card.VerifyCode, card.KeyId, card, BuildProofEnvelope(card, jwks.Issuer, jwks.Repository), null)
            : new CardVerificationResult(CardVerificationStatus.TamperedSignature, card.VerifyCode, card.KeyId, card, null, "ES256 digital signature check failed.");
    }

    /// <summary>Builds the proof envelope embedded into exported PNG cards.</summary>
    public static CardProofEnvelope BuildProofEnvelope(ContributorCard card, string issuer, string repository) => new(
        Version: card.SchemaVersion,
        Issuer: issuer,
        Repository: repository,
        KeyId: card.KeyId,
        VerifyCode: card.VerifyCode,
        CardNo: card.CardNo,
        GithubUserId: card.GithubUserId,
        Login: card.Login,
        Tier: card.Tier,
        Score: card.Stats.WeightedScore,
        IssuedAt: card.IssuedAt,
        CanonicalPayload: card.CanonicalPayload,
        Signature: card.Signature);

    /// <summary>Extracts and cryptographically verifies the embedded <c>TKCode-Card-Proof</c> chunk from a PNG file.</summary>
    public static CardVerificationResult VerifyPng(ReadOnlySpan<byte> pngBytes, ContributorJwks jwks, ContributorDataset? dataset = null)
    {
        if (pngBytes.Length < 8 || !pngBytes[..8].SequenceEqual(s_pngSignature))
        {
            return new CardVerificationResult(CardVerificationStatus.InvalidFormat, null, null, null, null, "Not a valid PNG file.");
        }

        var json = ExtractPngProofJson(pngBytes);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new CardVerificationResult(CardVerificationStatus.MissingProof, null, null, null, null, "PNG does not contain a TKCode-Card-Proof metadata chunk.");
        }

        CardProofEnvelope? proof;
        try
        {
            proof = JsonSerializer.Deserialize(json, ContributorJsonContext.Default.CardProofEnvelope);
        }
        catch (JsonException ex)
        {
            return new CardVerificationResult(CardVerificationStatus.InvalidFormat, null, null, null, null, $"Malformed proof JSON: {ex.Message}");
        }

        if (proof is null || string.IsNullOrEmpty(proof.CanonicalPayload) || string.IsNullOrEmpty(proof.Signature))
        {
            return new CardVerificationResult(CardVerificationStatus.InvalidFormat, null, null, null, null, "Incomplete proof payload.");
        }

        var key = FindKey(jwks, proof.KeyId);
        if (key is null)
        {
            return new CardVerificationResult(CardVerificationStatus.UnknownKey, proof.VerifyCode, proof.KeyId, null, proof, $"Unknown signing key '{proof.KeyId}'.");
        }

        var expectedCode = DeriveVerifyCode(proof.CardNo, proof.Signature);
        if (!string.Equals(expectedCode, proof.VerifyCode, StringComparison.OrdinalIgnoreCase))
        {
            return new CardVerificationResult(CardVerificationStatus.TamperedSignature, proof.VerifyCode, proof.KeyId, null, proof, "Embedded verification code does not match signature.");
        }

        // Cross-check envelope metadata against signed canonical payload so envelope fields cannot be spoofed.
        if (!EnvelopeMatchesSignedPayload(proof))
        {
            return new CardVerificationResult(CardVerificationStatus.TamperedSignature, proof.VerifyCode, proof.KeyId, null, proof, "Proof metadata disagrees with the signed payload.");
        }

        if (!VerifyEs256(key, proof.CanonicalPayload, proof.Signature))
        {
            return new CardVerificationResult(CardVerificationStatus.TamperedSignature, proof.VerifyCode, proof.KeyId, null, proof, "ES256 signature verification failed.");
        }

        var matched = dataset?.Contributors.FirstOrDefault(c => c.GithubUserId == proof.GithubUserId || c.CardNo == proof.CardNo);
        return new CardVerificationResult(CardVerificationStatus.Authentic, proof.VerifyCode, proof.KeyId, matched, proof, null);
    }

    private static bool EnvelopeMatchesSignedPayload(CardProofEnvelope proof)
    {
        try
        {
            using var doc = JsonDocument.Parse(proof.CanonicalPayload);
            var root = doc.RootElement;
            return root.TryGetProperty("no", out var no) && no.GetInt32() == proof.CardNo
                && root.TryGetProperty("uid", out var uid) && uid.GetInt64() == proof.GithubUserId
                && root.TryGetProperty("login", out var login) && string.Equals(login.GetString(), proof.Login, StringComparison.Ordinal)
                && root.TryGetProperty("tier", out var tier) && string.Equals(tier.GetString(), proof.Tier, StringComparison.Ordinal)
                && root.TryGetProperty("score", out var score) && score.GetInt32() == proof.Score
                && root.TryGetProperty("kid", out var kid) && string.Equals(kid.GetString(), proof.KeyId, StringComparison.Ordinal);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            return false;
        }
    }

    // ---- PNG iTXt chunk codec ----

    /// <summary>Embeds an uncompressed UTF-8 PNG <c>iTXt</c> chunk (<c>TKCode-Card-Proof</c>) right before <c>IEND</c>.</summary>
    public static byte[] EmbedPngProof(ReadOnlySpan<byte> pngBytes, CardProofEnvelope proof)
    {
        if (pngBytes.Length < 12 || !pngBytes[..8].SequenceEqual(s_pngSignature))
        {
            throw new ArgumentException("Input is not a valid PNG.", nameof(pngBytes));
        }

        var json = JsonSerializer.Serialize(proof, ContributorJsonContext.Default.CardProofEnvelope);
        var keywordBytes = Encoding.Latin1.GetBytes(ProofChunkKeyword);
        var textBytes = Encoding.UTF8.GetBytes(json);

        // iTXt layout: Keyword\0 + CompressionFlag(0) + CompressionMethod(0) + LanguageTag\0 + TranslatedKeyword\0 + UTF8Text
        var chunkData = new byte[keywordBytes.Length + 1 + 1 + 1 + 1 + 1 + textBytes.Length];
        var offset = 0;
        keywordBytes.CopyTo(chunkData, offset);
        offset += keywordBytes.Length;
        chunkData[offset++] = 0; // null separator after keyword
        chunkData[offset++] = 0; // compression flag = uncompressed
        chunkData[offset++] = 0; // compression method = 0
        chunkData[offset++] = 0; // empty language tag + null
        chunkData[offset++] = 0; // empty translated keyword + null
        textBytes.CopyTo(chunkData, offset);

        using var output = new MemoryStream(pngBytes.Length + chunkData.Length + 16);
        output.Write(pngBytes[..8]);

        var pos = 8;
        var inserted = false;
        while (pos + 12 <= pngBytes.Length)
        {
            var len = BinaryPrimitives.ReadInt32BigEndian(pngBytes.Slice(pos, 4));
            var type = pngBytes.Slice(pos + 4, 4);
            var total = 12 + len;
            if (len < 0 || pos + total > pngBytes.Length)
            {
                break;
            }

            // Strip any previous TKCode-Card-Proof chunk so re-embedding stays idempotent.
            if (type.SequenceEqual("iTXt"u8) && IsProofChunk(pngBytes.Slice(pos + 8, len)))
            {
                pos += total;
                continue;
            }

            if (type.SequenceEqual("IEND"u8) && !inserted)
            {
                WritePngChunk(output, "iTXt"u8, chunkData);
                inserted = true;
            }

            output.Write(pngBytes.Slice(pos, total));
            pos += total;
        }

        if (!inserted)
        {
            WritePngChunk(output, "iTXt"u8, chunkData);
        }

        return output.ToArray();
    }

    /// <summary>Extracts the raw UTF-8 JSON from the PNG <c>iTXt</c> <c>TKCode-Card-Proof</c> chunk, or null if absent.</summary>
    public static string? ExtractPngProofJson(ReadOnlySpan<byte> pngBytes)
    {
        if (pngBytes.Length < 12 || !pngBytes[..8].SequenceEqual(s_pngSignature))
        {
            return null;
        }

        var pos = 8;
        while (pos + 12 <= pngBytes.Length)
        {
            var len = BinaryPrimitives.ReadInt32BigEndian(pngBytes.Slice(pos, 4));
            var type = pngBytes.Slice(pos + 4, 4);
            if (len < 0 || pos + 12 + len > pngBytes.Length)
            {
                return null;
            }

            if (type.SequenceEqual("iTXt"u8))
            {
                var body = pngBytes.Slice(pos + 8, len);
                if (IsProofChunk(body))
                {
                    var keyEnd = body.IndexOf((byte)0);
                    if (keyEnd >= 0 && keyEnd + 3 < body.Length)
                    {
                        var compFlag = body[keyEnd + 1];
                        if (compFlag != 0)
                        {
                            return null;
                        }

                        var p = keyEnd + 3;
                        var langEnd = body[p..].IndexOf((byte)0);
                        if (langEnd < 0)
                        {
                            return null;
                        }

                        p += langEnd + 1;
                        var transEnd = body[p..].IndexOf((byte)0);
                        if (transEnd < 0)
                        {
                            return null;
                        }

                        p += transEnd + 1;
                        return Encoding.UTF8.GetString(body[p..]);
                    }
                }
            }
            else if (type.SequenceEqual("IEND"u8))
            {
                break;
            }

            pos += 12 + len;
        }

        return null;
    }

    private static bool IsProofChunk(ReadOnlySpan<byte> body)
    {
        var keyEnd = body.IndexOf((byte)0);
        if (keyEnd != ProofChunkKeyword.Length)
        {
            return false;
        }

        for (var i = 0; i < ProofChunkKeyword.Length; i++)
        {
            if (body[i] != (byte)ProofChunkKeyword[i])
            {
                return false;
            }
        }

        return true;
    }

    private static void WritePngChunk(Stream output, ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
    {
        Span<byte> word = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(word, data.Length);
        output.Write(word);
        output.Write(type);
        output.Write(data);
        var crc = Crc32(Crc32(0xFFFFFFFFu, type), data) ^ 0xFFFFFFFFu;
        BinaryPrimitives.WriteUInt32BigEndian(word, crc);
        output.Write(word);
    }

    private static uint[] BuildCrcTable()
    {
        var table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            var c = n;
            for (var k = 0; k < 8; k++)
            {
                c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            }

            table[n] = c;
        }

        return table;
    }

    private static uint Crc32(uint crc, ReadOnlySpan<byte> data)
    {
        foreach (var b in data)
        {
            crc = s_crcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        }

        return crc;
    }

    // ---- Base64Url & Key lookup ----

    public static ContributorJwk? FindKey(ContributorJwks jwks, string? keyId)
    {
        foreach (var k in jwks.Keys)
        {
            if (string.Equals(k.Kid, keyId, StringComparison.Ordinal))
            {
                return k;
            }
        }

        return null;
    }

    public static string Base64UrlEncode(ReadOnlySpan<byte> data) =>
        Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    public static bool TryBase64UrlDecode(string input, out byte[] bytes)
    {
        bytes = [];
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var padded = input.Replace('-', '+').Replace('_', '/');
        var mod = padded.Length % 4;
        if (mod == 2)
        {
            padded += "==";
        }
        else if (mod == 3)
        {
            padded += "=";
        }
        else if (mod == 1)
        {
            return false;
        }

        try
        {
            bytes = Convert.FromBase64String(padded);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] Pad32(byte[] raw)
    {
        if (raw.Length == 32)
        {
            return raw;
        }

        var dst = new byte[32];
        if (raw.Length < 32)
        {
            Buffer.BlockCopy(raw, 0, dst, 32 - raw.Length, raw.Length);
        }
        else
        {
            Buffer.BlockCopy(raw, raw.Length - 32, dst, 0, 32);
        }

        return dst;
    }

    // ---- Pure-C# NIST P-256 Jacobian elliptic curve arithmetic ----

    private readonly struct JacobianPoint(BigInteger x, BigInteger y, BigInteger z)
    {
        public static readonly JacobianPoint Infinity = new(BigInteger.Zero, BigInteger.One, BigInteger.Zero);
        public readonly BigInteger X = x;
        public readonly BigInteger Y = y;
        public readonly BigInteger Z = z;
        public bool IsInfinity => Z.IsZero;
    }

    private static BigInteger ParseHexUnsigned(string hex) =>
        new(Convert.FromHexString(hex), isUnsigned: true, isBigEndian: true);

    private static BigInteger FromBigEndianUnsigned(ReadOnlySpan<byte> bytes) =>
        new(bytes, isUnsigned: true, isBigEndian: true);

    private static BigInteger ModP(BigInteger v)
    {
        var r = v % s_p;
        return r.Sign < 0 ? r + s_p : r;
    }

    private static bool IsOnCurve(BigInteger x, BigInteger y)
    {
        var lhs = ModP(y * y);
        var rhs = ModP((((x * x) % s_p) * x) + (s_a * x) + s_b);
        return lhs == rhs;
    }

    private static JacobianPoint PointDouble(in JacobianPoint pt)
    {
        if (pt.IsInfinity || pt.Y.IsZero)
        {
            return JacobianPoint.Infinity;
        }

        var y2 = ModP(pt.Y * pt.Y);
        var s = ModP(4 * pt.X * y2);
        var z2 = ModP(pt.Z * pt.Z);
        // Because a = -3 mod p: M = 3*(X - Z^2)*(X + Z^2)
        var m = ModP(3 * (pt.X - z2) * (pt.X + z2));
        var x3 = ModP((m * m) - (2 * s));
        var y4 = ModP(y2 * y2);
        var y3 = ModP((m * (s - x3)) - (8 * y4));
        var z3 = ModP(2 * pt.Y * pt.Z);
        return new JacobianPoint(x3, y3, z3);
    }

    private static JacobianPoint PointAdd(in JacobianPoint p1, in JacobianPoint p2)
    {
        if (p1.IsInfinity)
        {
            return p2;
        }

        if (p2.IsInfinity)
        {
            return p1;
        }

        var z1z1 = ModP(p1.Z * p1.Z);
        var z2z2 = ModP(p2.Z * p2.Z);
        var u1 = ModP(p1.X * z2z2);
        var u2 = ModP(p2.X * z1z1);
        var s1 = ModP(p1.Y * p2.Z * z2z2);
        var s2 = ModP(p2.Y * p1.Z * z1z1);

        var h = ModP(u2 - u1);
        var r = ModP(s2 - s1);
        if (h.IsZero)
        {
            return r.IsZero ? PointDouble(p1) : JacobianPoint.Infinity;
        }

        var hh = ModP(h * h);
        var hhh = ModP(h * hh);
        var v = ModP(u1 * hh);
        var x3 = ModP((r * r) - hhh - (2 * v));
        var y3 = ModP((r * (v - x3)) - (s1 * hhh));
        var z3 = ModP(p1.Z * p2.Z * h);
        return new JacobianPoint(x3, y3, z3);
    }

    private static JacobianPoint ScalarMultiply(in JacobianPoint pt, BigInteger scalar)
    {
        if (scalar.IsZero || pt.IsInfinity)
        {
            return JacobianPoint.Infinity;
        }

        var result = JacobianPoint.Infinity;
        var addend = pt;
        var bits = scalar.GetBitLength();
        for (long i = 0; i < bits; i++)
        {
            if (((scalar >> (int)i) & BigInteger.One) == BigInteger.One)
            {
                result = PointAdd(result, addend);
            }

            addend = PointDouble(addend);
        }

        return result;
    }
}
