using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>Loads the signed contributor dataset, official public JWKS, and cached contributor avatars from gallery
/// assets (with optional host overrides for WebAssembly downloads and live refresh).</summary>
public static class ContributorDataStore
{
    private const string DatasetUri = "avares://TKCode.Arc.Gallery/Assets/Contributors/contributors.json";
    private const string JwksUri = "avares://TKCode.Arc.Gallery/Assets/Contributors/jwks.json";

    private static readonly ConcurrentDictionary<string, Bitmap?> s_avatarCache = new(StringComparer.OrdinalIgnoreCase);
    private static ContributorDataset? s_dataset;
    private static ContributorJwks? s_jwks;

    /// <summary>Optional browser-host PNG download hook: <c>(fileName, pngBytes) =&gt; downloaded</c>.
    /// Desktop hosts leave this null and use Avalonia's <c>IStorageProvider.SaveFilePickerAsync</c>.</summary>
    public static Func<string, byte[], Task<bool>>? BrowserDownloadHandler { get; set; }

    /// <summary>Optional browser-host share origin (defaults to <c>https://docs.tkcode.si</c>).</summary>
    public static string SiteOrigin { get; set; } = ContributorDataset.DefaultSiteOrigin;

    /// <summary>The official signed contributor dataset bundled in the gallery.</summary>
    public static ContributorDataset Dataset => s_dataset ??= LoadDataset();

    /// <summary>The official public JWKS used to verify card signatures and PNG proof chunks.</summary>
    public static ContributorJwks Jwks => s_jwks ??= LoadJwks();

    /// <summary>Returns the contributor card matching a route slug (GitHub login, numeric user ID, or card number).</summary>
    public static ContributorCard? FindBySlug(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var trimmed = slug.Trim().TrimStart('@');
        var list = Dataset.Contributors;

        foreach (var card in list)
        {
            if (string.Equals(card.Login, trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return card;
            }
        }

        if (long.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var num))
        {
            foreach (var card in list)
            {
                if (card.GithubUserId == num || card.CardNo == num)
                {
                    return card;
                }
            }
        }

        return null;
    }

    /// <summary>Verifies a contributor card by short verification code (<c>ARC-XXXX-XXXXXX</c>), GitHub login, or card number.</summary>
    public static CardVerificationResult VerifyByCodeOrQuery(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new CardVerificationResult(CardVerificationStatus.NotFound, null, null, null, null, "Enter a verification code or GitHub handle.");
        }

        var normalized = ContributorCrypto.NormalizeVerifyCode(query);
        ContributorCard? card = null;
        foreach (var candidate in Dataset.Contributors)
        {
            if (string.Equals(candidate.VerifyCode, normalized, StringComparison.OrdinalIgnoreCase))
            {
                card = candidate;
                break;
            }
        }

        card ??= FindBySlug(query);
        if (card is null)
        {
            return new CardVerificationResult(CardVerificationStatus.NotFound, normalized, null, null, null, "No official TKCode.Arc contributor card matches that code.");
        }

        return ContributorCrypto.VerifyCard(card, Jwks);
    }

    /// <summary>Extracts and cryptographically verifies the embedded <c>TKCode-Card-Proof</c> chunk from an exported PNG.</summary>
    public static CardVerificationResult VerifyPng(ReadOnlySpan<byte> pngBytes) =>
        ContributorCrypto.VerifyPng(pngBytes, Jwks, Dataset);

    /// <summary>Loads the contributor's cached avatar bitmap from gallery assets, or null when none is bundled.</summary>
    public static Bitmap? TryGetAvatarBitmap(ContributorCard card)
    {
        if (string.IsNullOrWhiteSpace(card.AvatarAsset))
        {
            return null;
        }

        return s_avatarCache.GetOrAdd(card.AvatarAsset, static asset =>
        {
            try
            {
                var uri = new Uri($"avares://TKCode.Arc.Gallery/Assets/Contributors/{asset}");
                if (!AssetLoader.Exists(uri))
                {
                    return null;
                }

                using var stream = AssetLoader.Open(uri);
                return new Bitmap(stream);
            }
            catch (Exception)
            {
                return null;
            }
        });
    }

    /// <summary>Returns the raw official JWKS JSON for display or static site publication.</summary>
    public static string GetJwksJson() =>
        JsonSerializer.Serialize(Jwks, ContributorPrettyJsonContext.Default.ContributorJwks);

    /// <summary>Returns the raw signed dataset JSON for static site publication.</summary>
    public static string GetDatasetJson() =>
        JsonSerializer.Serialize(Dataset, ContributorPrettyJsonContext.Default.ContributorDataset);

    private static ContributorDataset LoadDataset()
    {
        try
        {
            var uri = new Uri(DatasetUri);
            if (AssetLoader.Exists(uri))
            {
                using var stream = AssetLoader.Open(uri);
                if (JsonSerializer.Deserialize(stream, ContributorJsonContext.Default.ContributorDataset) is { } parsed)
                {
                    return parsed;
                }
            }
        }
        catch (Exception)
        {
            // Fall back to an empty dataset if the resource is missing in a minimal test host.
        }

        return new ContributorDataset(
            ContributorDataset.CurrentSchemaVersion,
            ContributorDataset.DefaultRepository,
            ContributorDataset.DefaultSiteOrigin,
            DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture),
            "tkcode-arc-2026-01",
            0,
            []);
    }

    private static ContributorJwks LoadJwks()
    {
        try
        {
            var uri = new Uri(JwksUri);
            if (AssetLoader.Exists(uri))
            {
                using var stream = AssetLoader.Open(uri);
                if (JsonSerializer.Deserialize(stream, ContributorJsonContext.Default.ContributorJwks) is { } parsed)
                {
                    return parsed;
                }
            }
        }
        catch (Exception)
        {
            // Fall back to empty keyset.
        }

        return new ContributorJwks(ContributorDataset.DefaultSiteOrigin, ContributorDataset.DefaultRepository, []);
    }
}
