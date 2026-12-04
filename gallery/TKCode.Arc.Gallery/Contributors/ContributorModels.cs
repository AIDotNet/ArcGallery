using System.Text.Json.Serialization;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>Metallic tier derived from a contributor's weighted score in AIDotNet/TKCode.Arc.</summary>
public static class ContributorTier
{
    public const string Obsidian = "obsidian";
    public const string Titanium = "titanium";
    public const string Amber = "amber";

    public static string FromScore(int weightedScore) => weightedScore >= 100
        ? Obsidian
        : weightedScore >= 25
            ? Titanium
            : Amber;
}

/// <summary>One official verified contribution item displayed on the back of a contributor card.</summary>
public sealed record ContributorHighlight(
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("ref")] string Ref,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("insight")] string? Insight,
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("version")] string? Version,
    [property: JsonPropertyName("date")] string Date);

/// <summary>Aggregated contribution counters strictly from AIDotNet/TKCode.Arc.</summary>
public sealed record ContributorStats(
    [property: JsonPropertyName("mergedPrs")] int MergedPrs,
    [property: JsonPropertyName("commits")] int Commits,
    [property: JsonPropertyName("releases")] int Releases,
    [property: JsonPropertyName("issues")] int Issues,
    [property: JsonPropertyName("additions")] int Additions,
    [property: JsonPropertyName("deletions")] int Deletions,
    [property: JsonPropertyName("weightedScore")] int WeightedScore);

/// <summary>A verified contributor card signed with ES256 and bound to an immutable GitHub user ID.</summary>
public sealed record ContributorCard(
    [property: JsonPropertyName("schemaVersion")] int SchemaVersion,
    [property: JsonPropertyName("cardNo")] int CardNo,
    [property: JsonPropertyName("githubUserId")] long GithubUserId,
    [property: JsonPropertyName("login")] string Login,
    [property: JsonPropertyName("displayName")] string DisplayName,
    [property: JsonPropertyName("avatarUrl")] string AvatarUrl,
    [property: JsonPropertyName("avatarAsset")] string? AvatarAsset,
    [property: JsonPropertyName("profileUrl")] string ProfileUrl,
    [property: JsonPropertyName("tier")] string Tier,
    [property: JsonPropertyName("roleTitleEn")] string RoleTitleEn,
    [property: JsonPropertyName("roleTitleZh")] string RoleTitleZh,
    [property: JsonPropertyName("roleTitleZhTw")] string RoleTitleZhTw,
    [property: JsonPropertyName("firstVersion")] string FirstVersion,
    [property: JsonPropertyName("firstContributionAt")] string FirstContributionAt,
    [property: JsonPropertyName("lastContributionAt")] string LastContributionAt,
    [property: JsonPropertyName("stats")] ContributorStats Stats,
    [property: JsonPropertyName("highlights")] IReadOnlyList<ContributorHighlight> Highlights,
    [property: JsonPropertyName("totalHighlightsCount")] int TotalHighlightsCount,
    [property: JsonPropertyName("authorNote")] string? AuthorNote,
    [property: JsonPropertyName("patternSeed")] string PatternSeed,
    [property: JsonPropertyName("issuedAt")] string IssuedAt,
    [property: JsonPropertyName("keyId")] string KeyId,
    [property: JsonPropertyName("verifyCode")] string VerifyCode,
    [property: JsonPropertyName("signature")] string Signature,
    [property: JsonPropertyName("canonicalPayload")] string CanonicalPayload)
{
    public string FormattedCardNo => CardNo.ToString("D4", System.Globalization.CultureInfo.InvariantCulture);

    public string SharePath => $"/c/{Login}";

    public string ShareUrl(string siteOrigin = ContributorDataset.DefaultSiteOrigin) =>
        $"{siteOrigin.TrimEnd('/')}/c/{Uri.EscapeDataString(Login)}";

    public string RoleTitleForLanguage(string? languageTag) => languageTag switch
    {
        "zh-CN" => RoleTitleZh,
        "zh-TW" => RoleTitleZhTw,
        _ => RoleTitleEn,
    };
}

/// <summary>Public EC P-256 JWK published for offline/client-side verification.</summary>
public sealed record ContributorJwk(
    [property: JsonPropertyName("kty")] string Kty,
    [property: JsonPropertyName("crv")] string Crv,
    [property: JsonPropertyName("alg")] string Alg,
    [property: JsonPropertyName("use")] string Use,
    [property: JsonPropertyName("kid")] string Kid,
    [property: JsonPropertyName("x")] string X,
    [property: JsonPropertyName("y")] string Y);

/// <summary>JWKS document listing official public verification keys.</summary>
public sealed record ContributorJwks(
    [property: JsonPropertyName("issuer")] string Issuer,
    [property: JsonPropertyName("repository")] string Repository,
    [property: JsonPropertyName("keys")] IReadOnlyList<ContributorJwk> Keys);

/// <summary>Full signed contributors dataset bundled with ArcGallery and published statically.</summary>
public sealed record ContributorDataset(
    [property: JsonPropertyName("schemaVersion")] int SchemaVersion,
    [property: JsonPropertyName("repository")] string Repository,
    [property: JsonPropertyName("siteOrigin")] string SiteOrigin,
    [property: JsonPropertyName("syncedAt")] string SyncedAt,
    [property: JsonPropertyName("keyId")] string KeyId,
    [property: JsonPropertyName("totalWeightedScore")] int TotalWeightedScore,
    [property: JsonPropertyName("contributors")] IReadOnlyList<ContributorCard> Contributors)
{
    public const string DefaultRepository = "AIDotNet/TKCode.Arc";
    public const string DefaultSiteOrigin = "https://docs.tkcode.si";
    public const int CurrentSchemaVersion = 1;
}

/// <summary>Embedded inside exported PNG files under the iTXt chunk keyword <c>TKCode-Card-Proof</c>.</summary>
public sealed record CardProofEnvelope(
    [property: JsonPropertyName("v")] int Version,
    [property: JsonPropertyName("issuer")] string Issuer,
    [property: JsonPropertyName("repo")] string Repository,
    [property: JsonPropertyName("kid")] string KeyId,
    [property: JsonPropertyName("code")] string VerifyCode,
    [property: JsonPropertyName("cardNo")] int CardNo,
    [property: JsonPropertyName("uid")] long GithubUserId,
    [property: JsonPropertyName("login")] string Login,
    [property: JsonPropertyName("tier")] string Tier,
    [property: JsonPropertyName("score")] int Score,
    [property: JsonPropertyName("issuedAt")] string IssuedAt,
    [property: JsonPropertyName("payload")] string CanonicalPayload,
    [property: JsonPropertyName("sig")] string Signature);

/// <summary>Optional repository curation file allowing maintainers or PR-submitted personal notes (≤60 chars)
/// and highlighted insights without affecting cryptographic immutability of official contributions.</summary>
public sealed record ContributorCurationEntry(
    [property: JsonPropertyName("authorNote")] string? AuthorNote = null,
    [property: JsonPropertyName("roleTitleEn")] string? RoleTitleEn = null,
    [property: JsonPropertyName("roleTitleZh")] string? RoleTitleZh = null,
    [property: JsonPropertyName("roleTitleZhTw")] string? RoleTitleZhTw = null,
    [property: JsonPropertyName("displayName")] string? DisplayName = null);

public sealed record ContributorCurationFile(
    [property: JsonPropertyName("excludedLogins")] IReadOnlyList<string>? ExcludedLogins = null,
    [property: JsonPropertyName("entries")] IReadOnlyDictionary<string, ContributorCurationEntry>? Entries = null);

public enum CardVerificationStatus
{
    Authentic,
    TamperedSignature,
    UnknownKey,
    NotFound,
    MissingProof,
    InvalidFormat,
}

public sealed record CardVerificationResult(
    CardVerificationStatus Status,
    string? VerifyCode,
    string? KeyId,
    ContributorCard? MatchedCard,
    CardProofEnvelope? Proof,
    string? Detail)
{
    public bool IsAuthentic => Status == CardVerificationStatus.Authentic;
}
