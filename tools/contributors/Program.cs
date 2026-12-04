using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TKCode.Arc.Gallery.Contributors;

namespace TKCode.Arc.Gallery.ContributorsTool;

/// <summary>
/// Offline sync and ES256 signing tool for TKCode.Arc contributor cards.
/// Strictly collects contributions from <c>AIDotNet/TKCode.Arc</c>, preserves permanent card numbers,
/// signs every card with ECDSA P-256 (ES256), exports the public JWKS, and caches contributor avatars.
///
/// Usage:
///   dotnet run --project tools/contributors -- [--repo AIDotNet/TKCode.Arc] [--out gallery/TKCode.Arc.Gallery/Assets/Contributors] [--key-id tkcode-arc-2026-01]
///
/// Environment variables:
///   GITHUB_TOKEN                         Optional GitHub PAT for higher API rate limits.
///   TKCODE_CONTRIBUTOR_SIGNING_KEY_PEM   Optional EC P-256 private key PEM; otherwise read/generated in .work/contributor-signing-key.pem (gitignored).
/// </summary>
internal static class Program
{
    private const string DefaultRepo = ContributorDataset.DefaultRepository;
    private const string DefaultSite = ContributorDataset.DefaultSiteOrigin;
    private const string DefaultKeyId = "tkcode-arc-2026-01";

    private static readonly HashSet<string> s_defaultExcludedBots = new(StringComparer.OrdinalIgnoreCase)
    {
        "dependabot[bot]",
        "github-actions[bot]",
        "renovate[bot]",
        "copilot-swe-agent[bot]",
        "claude[bot]",
        "web-flow",
    };

    public static async Task<int> Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        var repoRoot = FindRepoRoot();
        var repository = DefaultRepo;
        var outDir = Path.Combine(repoRoot, "gallery", "TKCode.Arc.Gallery", "Assets", "Contributors");
        var keyId = DefaultKeyId;
        var siteOrigin = DefaultSite;
        var fetchAvatars = true;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--repo" when i + 1 < args.Length:
                    repository = args[++i];
                    break;
                case "--out" when i + 1 < args.Length:
                    outDir = Path.GetFullPath(args[++i]);
                    break;
                case "--key-id" when i + 1 < args.Length:
                    keyId = args[++i];
                    break;
                case "--site" when i + 1 < args.Length:
                    siteOrigin = args[++i].TrimEnd('/');
                    break;
                case "--no-avatars":
                    fetchAvatars = false;
                    break;
            }
        }

        Directory.CreateDirectory(outDir);
        var avatarsDir = Path.Combine(outDir, "avatars");
        Directory.CreateDirectory(avatarsDir);

        var existingPath = Path.Combine(outDir, "contributors.json");
        var curationPath = Path.Combine(outDir, "curation.json");
        var jwksPath = Path.Combine(outDir, "jwks.json");

        var existingCardNumbers = LoadExistingCardNumbers(existingPath);
        var curation = LoadCuration(curationPath);
        var excluded = new HashSet<string>(s_defaultExcludedBots, StringComparer.OrdinalIgnoreCase);
        if (curation?.ExcludedLogins is not null)
        {
            foreach (var login in curation.ExcludedLogins)
            {
                if (!string.IsNullOrWhiteSpace(login))
                {
                    excluded.Add(login.Trim());
                }
            }
        }

        using var http = CreateGitHubClient();
        Console.WriteLine($"Syncing contributors strictly from {repository} ...");

        var releases = await FetchReleasesAsync(http, repository);
        Console.WriteLine($"  Releases: {releases.Count}");

        var mergedPrs = await FetchMergedPrsAsync(http, repository);
        Console.WriteLine($"  Merged PRs: {mergedPrs.Count}");

        var commits = await FetchCommitsAsync(http, repository);
        Console.WriteLine($"  Main-branch commits scanned: {commits.Count}");

        var issues = await FetchCreditedIssuesAsync(http, repository);
        Console.WriteLine($"  Credited issues: {issues.Count}");

        var buckets = new Dictionary<long, ContributorAccumulator>();
        var prMergeShas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var prNumbers = new HashSet<int>();

        ContributorAccumulator GetOrAdd(long uid, string login, string avatarUrl, string profileUrl)
        {
            if (!buckets.TryGetValue(uid, out var acc))
            {
                acc = new ContributorAccumulator(uid, login, avatarUrl, profileUrl);
                buckets[uid] = acc;
            }
            else
            {
                acc.Login = login;
                if (!string.IsNullOrWhiteSpace(avatarUrl))
                {
                    acc.AvatarUrl = avatarUrl;
                }
            }

            return acc;
        }

        // 1. Merged PRs
        foreach (var pr in mergedPrs)
        {
            if (!string.IsNullOrEmpty(pr.MergeCommitSha))
            {
                prMergeShas.Add(pr.MergeCommitSha);
            }

            prNumbers.Add(pr.Number);
            if (IsBot(pr.UserLogin, excluded))
            {
                continue;
            }

            var acc = GetOrAdd(pr.UserId, pr.UserLogin, pr.AvatarUrl, pr.ProfileUrl);
            acc.MergedPrs++;
            acc.Additions += pr.Additions;
            acc.Deletions += pr.Deletions;
            acc.PrPoints += ContributorScoring.ScoreMergedPr(pr.Title, pr.Additions, pr.Deletions);
            acc.RecordDate(pr.MergedAt);
            var version = FindReleaseVersionForDate(releases, pr.MergedAt);
            acc.AddHighlight(new HighlightCandidate(
                Priority: 100 + ContributorScoring.ScoreMergedPr(pr.Title, pr.Additions, pr.Deletions),
                Highlight: new ContributorHighlight(
                    Kind: "pr",
                    Ref: $"#{pr.Number}",
                    Title: CleanTitle(pr.Title),
                    Insight: ContributorScoring.ExtractInsight(pr.Body),
                    Url: pr.HtmlUrl,
                    Version: version,
                    Date: pr.MergedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }

        // 2. Direct non-merge commits on default branch (not already accounted for by merged PRs)
        foreach (var commit in commits)
        {
            if (commit.ParentCount > 1 || prMergeShas.Contains(commit.Sha))
            {
                continue;
            }

            if (ExtractTrailingPrNumber(commit.Subject) is { } embeddedPr && prNumbers.Contains(embeddedPr))
            {
                continue;
            }

            if (commit.AuthorId <= 0 || IsBot(commit.AuthorLogin, excluded))
            {
                continue;
            }

            var acc = GetOrAdd(commit.AuthorId, commit.AuthorLogin, commit.AvatarUrl, commit.ProfileUrl);
            acc.DirectCommits++;
            acc.DirectCommitPoints += ContributorScoring.ScoreDirectCommit(commit.Subject);
            acc.RecordDate(commit.Date);
            var version = FindReleaseVersionForDate(releases, commit.Date);
            acc.AddHighlight(new HighlightCandidate(
                Priority: 60 + ContributorScoring.ScoreDirectCommit(commit.Subject),
                Highlight: new ContributorHighlight(
                    Kind: "commit",
                    Ref: commit.Sha[..Math.Min(7, commit.Sha.Length)],
                    Title: CleanTitle(commit.Subject),
                    Insight: ContributorScoring.ExtractInsight(commit.Body),
                    Url: commit.HtmlUrl,
                    Version: version,
                    Date: commit.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }

        // 3. Releases
        foreach (var rel in releases)
        {
            if (rel.AuthorId <= 0 || IsBot(rel.AuthorLogin, excluded))
            {
                continue;
            }

            var acc = GetOrAdd(rel.AuthorId, rel.AuthorLogin, rel.AvatarUrl, rel.ProfileUrl);
            acc.Releases++;
            acc.RecordDate(rel.PublishedAt);
            acc.AddHighlight(new HighlightCandidate(
                Priority: 85,
                Highlight: new ContributorHighlight(
                    Kind: "release",
                    Ref: rel.TagName,
                    Title: string.IsNullOrWhiteSpace(rel.Name) ? $"Release {rel.TagName}" : CleanTitle(rel.Name),
                    Insight: ContributorScoring.ExtractInsight(rel.Body),
                    Url: rel.HtmlUrl,
                    Version: rel.TagName,
                    Date: rel.PublishedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }

        // 4. Credited community issues (closed as completed)
        foreach (var issue in issues)
        {
            if (issue.UserId <= 0 || IsBot(issue.UserLogin, excluded))
            {
                continue;
            }

            var acc = GetOrAdd(issue.UserId, issue.UserLogin, issue.AvatarUrl, issue.ProfileUrl);
            acc.CreditedIssues++;
            acc.RecordDate(issue.CreatedAt);
            var version = FindReleaseVersionForDate(releases, issue.ClosedAt ?? issue.CreatedAt);
            acc.AddHighlight(new HighlightCandidate(
                Priority: 40,
                Highlight: new ContributorHighlight(
                    Kind: "issue",
                    Ref: $"#{issue.Number}",
                    Title: CleanTitle(issue.Title),
                    Insight: ContributorScoring.ExtractInsight(issue.Body),
                    Url: issue.HtmlUrl,
                    Version: version,
                    Date: issue.CreatedAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }

        // Resolve display names & download cached avatars
        var ordered = buckets.Values
            .OrderBy(b => existingCardNumbers.TryGetValue(b.GithubUserId, out var no) ? no : int.MaxValue)
            .ThenByDescending(b => b.MergedPrs > 0 || b.DirectCommits > 0)
            .ThenBy(b => b.FirstContributionAt)
            .ThenBy(b => b.GithubUserId)
            .ToList();

        var nextCardNo = existingCardNumbers.Values.DefaultIfEmpty(0).Max() + 1;
        foreach (var acc in ordered)
        {
            if (!existingCardNumbers.TryGetValue(acc.GithubUserId, out var cardNo))
            {
                cardNo = nextCardNo++;
            }

            acc.CardNo = cardNo;
            acc.DisplayName = await ResolveDisplayNameAsync(http, acc.Login);
            if (fetchAvatars && !string.IsNullOrWhiteSpace(acc.AvatarUrl))
            {
                acc.AvatarAsset = await DownloadAvatarAsync(http, acc.GithubUserId, acc.AvatarUrl, avatarsDir);
            }
        }

        // Load or create ECDSA P-256 signing key (private key stays strictly in env or gitignored .work/)
        using var signingKey = LoadOrCreateSigningKey(repoRoot);
        var publicJwk = ContributorCrypto.ExportPublicJwk(signingKey, keyId);
        var jwks = new ContributorJwks(siteOrigin, repository, [publicJwk]);
        var issuedAt = DateTimeOffset.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);

        var cards = new List<ContributorCard>(ordered.Count);
        foreach (var acc in ordered)
        {
            var stats = new ContributorStats(
                MergedPrs: acc.MergedPrs,
                Commits: acc.DirectCommits,
                Releases: acc.Releases,
                Issues: acc.CreditedIssues,
                Additions: acc.Additions,
                Deletions: acc.Deletions,
                WeightedScore: ContributorScoring.ComputeWeightedScore(acc.PrPoints, acc.DirectCommitPoints, acc.Releases, acc.CreditedIssues));

            var tier = ContributorTier.FromScore(stats.WeightedScore);
            var (roleEn, roleZh, roleZhTw) = ContributorScoring.DeriveRoleTitle(acc.CardNo, tier, stats);

            ContributorCurationEntry? curated = null;
            if (curation?.Entries is not null)
            {
                curation.Entries.TryGetValue(acc.Login, out curated);
                curated ??= curation.Entries.TryGetValue(acc.GithubUserId.ToString(CultureInfo.InvariantCulture), out var byUid) ? byUid : null;
            }

            var displayName = !string.IsNullOrWhiteSpace(curated?.DisplayName) ? curated.DisplayName.Trim() : acc.DisplayName;
            var authorNote = ContributorScoring.SanitizeAuthorNote(curated?.AuthorNote);
            if (!string.IsNullOrWhiteSpace(curated?.RoleTitleEn))
            {
                roleEn = curated.RoleTitleEn.Trim();
            }

            if (!string.IsNullOrWhiteSpace(curated?.RoleTitleZh))
            {
                roleZh = curated.RoleTitleZh.Trim();
            }

            if (!string.IsNullOrWhiteSpace(curated?.RoleTitleZhTw))
            {
                roleZhTw = curated.RoleTitleZhTw.Trim();
            }

            var firstVersion = FindReleaseVersionForDate(releases, acc.FirstContributionAt) ?? "v1.0.0";
            var firstAt = acc.FirstContributionAt.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var lastAt = acc.LastContributionAt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var topHighlights = acc.Highlights
                .OrderByDescending(h => h.Priority)
                .ThenByDescending(h => h.Highlight.Date, StringComparer.Ordinal)
                .DistinctBy(h => h.Highlight.Ref, StringComparer.OrdinalIgnoreCase)
                .Take(6)
                .Select(h => h.Highlight)
                .ToList();

            var canonicalPayload = ContributorCrypto.BuildCanonicalPayload(
                ContributorDataset.CurrentSchemaVersion,
                siteOrigin,
                repository,
                acc.CardNo,
                acc.GithubUserId,
                acc.Login,
                tier,
                stats,
                firstVersion,
                firstAt,
                authorNote,
                issuedAt,
                keyId);

            var signature = ContributorCrypto.SignEs256(signingKey, canonicalPayload);
            var verifyCode = ContributorCrypto.DeriveVerifyCode(acc.CardNo, signature);
            var patternSeed = ContributorCrypto.ComputePatternSeed(acc.GithubUserId, acc.CardNo, keyId);

            var card = new ContributorCard(
                SchemaVersion: ContributorDataset.CurrentSchemaVersion,
                CardNo: acc.CardNo,
                GithubUserId: acc.GithubUserId,
                Login: acc.Login,
                DisplayName: displayName,
                AvatarUrl: acc.AvatarUrl,
                AvatarAsset: acc.AvatarAsset,
                ProfileUrl: acc.ProfileUrl,
                Tier: tier,
                RoleTitleEn: roleEn,
                RoleTitleZh: roleZh,
                RoleTitleZhTw: roleZhTw,
                FirstVersion: firstVersion,
                FirstContributionAt: firstAt,
                LastContributionAt: lastAt,
                Stats: stats,
                Highlights: topHighlights,
                TotalHighlightsCount: acc.Highlights.Count,
                AuthorNote: authorNote,
                PatternSeed: patternSeed,
                IssuedAt: issuedAt,
                KeyId: keyId,
                VerifyCode: verifyCode,
                Signature: signature,
                CanonicalPayload: canonicalPayload);

            // Immediate cryptographic self-check using the exact pure-C# verifier used at runtime.
            var check = ContributorCrypto.VerifyCard(card, jwks);
            if (!check.IsAuthentic)
            {
                Console.Error.WriteLine($"FATAL: ES256 self-verification failed for #{card.CardNo} @{card.Login}: {check.Detail}");
                return 1;
            }

            cards.Add(card);
        }

        // Order leaderboard: weighted score desc, then permanent card number asc.
        cards.Sort((a, b) =>
        {
            var cmp = b.Stats.WeightedScore.CompareTo(a.Stats.WeightedScore);
            return cmp != 0 ? cmp : a.CardNo.CompareTo(b.CardNo);
        });

        var dataset = new ContributorDataset(
            SchemaVersion: ContributorDataset.CurrentSchemaVersion,
            Repository: repository,
            SiteOrigin: siteOrigin,
            SyncedAt: issuedAt,
            KeyId: keyId,
            TotalWeightedScore: cards.Sum(c => c.Stats.WeightedScore),
            Contributors: cards);

        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        await File.WriteAllTextAsync(existingPath, JsonSerializer.Serialize(dataset, ContributorPrettyJsonContext.Default.ContributorDataset), utf8);
        await File.WriteAllTextAsync(jwksPath, JsonSerializer.Serialize(jwks, ContributorPrettyJsonContext.Default.ContributorJwks), utf8);

        Console.WriteLine($"Signed and verified {cards.Count} contributors (total score {dataset.TotalWeightedScore})");
        Console.WriteLine($"  Obsidian: {cards.Count(c => c.Tier == ContributorTier.Obsidian)}, Titanium: {cards.Count(c => c.Tier == ContributorTier.Titanium)}, Amber: {cards.Count(c => c.Tier == ContributorTier.Amber)}");
        Console.WriteLine($"  Dataset: {existingPath}");
        Console.WriteLine($"  JWKS:    {jwksPath}");
        return 0;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "ArcGallery.slnx")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        return Directory.GetCurrentDirectory();
    }

    private static HttpClient CreateGitHubClient()
    {
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("TKCode.Arc-Gallery-ContributorsTool/1.0");
        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        var token = Environment.GetEnvironmentVariable("GITHUB_TOKEN") ?? Environment.GetEnvironmentVariable("GH_TOKEN");
        if (!string.IsNullOrWhiteSpace(token))
        {
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());
        }

        return http;
    }

    private static ECDsa LoadOrCreateSigningKey(string repoRoot)
    {
        var envPem = Environment.GetEnvironmentVariable("TKCODE_CONTRIBUTOR_SIGNING_KEY_PEM");
        if (!string.IsNullOrWhiteSpace(envPem))
        {
            var key = ECDsa.Create();
            key.ImportFromPem(envPem);
            return key;
        }

        var localKeyPath = Path.Combine(repoRoot, ".work", "contributor-signing-key.pem");
        if (File.Exists(localKeyPath))
        {
            var key = ECDsa.Create();
            key.ImportFromPem(File.ReadAllText(localKeyPath));
            return key;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(localKeyPath)!);
        var created = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        File.WriteAllText(localKeyPath, created.ExportECPrivateKeyPem());
        Console.WriteLine($"Generated local ECDSA P-256 signing key at {localKeyPath} (gitignored).");
        return created;
    }

    private static Dictionary<long, int> LoadExistingCardNumbers(string path)
    {
        var map = new Dictionary<long, int>();
        if (!File.Exists(path))
        {
            return map;
        }

        try
        {
            var dataset = JsonSerializer.Deserialize(File.ReadAllText(path), ContributorJsonContext.Default.ContributorDataset);
            if (dataset is not null)
            {
                foreach (var c in dataset.Contributors)
                {
                    map[c.GithubUserId] = c.CardNo;
                }
            }
        }
        catch (Exception)
        {
            // Ignore malformed prior file.
        }

        return map;
    }

    private static ContributorCurationFile? LoadCuration(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize(File.ReadAllText(path), ContributorJsonContext.Default.ContributorCurationFile);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Warning: failed to read {path}: {ex.Message}");
            return null;
        }
    }

    private static async Task<List<ReleaseItem>> FetchReleasesAsync(HttpClient http, string repo)
    {
        var list = new List<ReleaseItem>();
        for (var page = 1; page <= 3; page++)
        {
            using var doc = await GetJsonAsync(http, $"https://api.github.com/repos/{repo}/releases?per_page=100&page={page}");
            if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            {
                break;
            }

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                if (el.TryGetProperty("draft", out var draft) && draft.GetBoolean())
                {
                    continue;
                }

                var tag = GetString(el, "tag_name");
                if (string.IsNullOrEmpty(tag))
                {
                    continue;
                }

                var published = ParseDate(GetString(el, "published_at") ?? GetString(el, "created_at"));
                long authorId = 0;
                var authorLogin = string.Empty;
                var avatarUrl = string.Empty;
                var profileUrl = string.Empty;
                if (el.TryGetProperty("author", out var author) && author.ValueKind == JsonValueKind.Object)
                {
                    authorId = GetInt64(author, "id");
                    authorLogin = GetString(author, "login") ?? string.Empty;
                    avatarUrl = GetString(author, "avatar_url") ?? string.Empty;
                    profileUrl = GetString(author, "html_url") ?? string.Empty;
                }

                list.Add(new ReleaseItem(
                    tag,
                    GetString(el, "name") ?? tag,
                    GetString(el, "body"),
                    GetString(el, "html_url") ?? $"https://github.com/{repo}/releases/tag/{tag}",
                    published,
                    authorId,
                    authorLogin,
                    avatarUrl,
                    profileUrl));
            }

            if (doc.RootElement.GetArrayLength() < 100)
            {
                break;
            }
        }

        list.Sort((a, b) => a.PublishedAt.CompareTo(b.PublishedAt));
        return list;
    }

    private static async Task<List<PrItem>> FetchMergedPrsAsync(HttpClient http, string repo)
    {
        var list = new List<PrItem>();
        for (var page = 1; page <= 5; page++)
        {
            using var doc = await GetJsonAsync(http, $"https://api.github.com/repos/{repo}/pulls?state=closed&sort=updated&direction=desc&per_page=100&page={page}");
            if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            {
                break;
            }

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                var mergedAtRaw = GetString(el, "merged_at");
                if (string.IsNullOrEmpty(mergedAtRaw))
                {
                    continue;
                }

                if (!el.TryGetProperty("user", out var user) || user.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                list.Add(new PrItem(
                    Number: GetInt32(el, "number"),
                    Title: GetString(el, "title") ?? string.Empty,
                    Body: GetString(el, "body"),
                    HtmlUrl: GetString(el, "html_url") ?? string.Empty,
                    MergeCommitSha: GetString(el, "merge_commit_sha") ?? string.Empty,
                    MergedAt: ParseDate(mergedAtRaw),
                    Additions: GetInt32(el, "additions"),
                    Deletions: GetInt32(el, "deletions"),
                    UserId: GetInt64(user, "id"),
                    UserLogin: GetString(user, "login") ?? string.Empty,
                    AvatarUrl: GetString(user, "avatar_url") ?? string.Empty,
                    ProfileUrl: GetString(user, "html_url") ?? string.Empty));
            }

            if (doc.RootElement.GetArrayLength() < 100)
            {
                break;
            }
        }

        return list;
    }

    private static async Task<List<CommitItem>> FetchCommitsAsync(HttpClient http, string repo)
    {
        var list = new List<CommitItem>();
        for (var page = 1; page <= 6; page++)
        {
            using var doc = await GetJsonAsync(http, $"https://api.github.com/repos/{repo}/commits?per_page=100&page={page}");
            if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            {
                break;
            }

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                var sha = GetString(el, "sha") ?? string.Empty;
                var parentCount = el.TryGetProperty("parents", out var parents) && parents.ValueKind == JsonValueKind.Array ? parents.GetArrayLength() : 0;
                if (!el.TryGetProperty("author", out var author) || author.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                var message = string.Empty;
                var date = DateTimeOffset.UtcNow;
                if (el.TryGetProperty("commit", out var commitObj) && commitObj.ValueKind == JsonValueKind.Object)
                {
                    message = GetString(commitObj, "message") ?? string.Empty;
                    if (commitObj.TryGetProperty("author", out var cAuthor) && cAuthor.ValueKind == JsonValueKind.Object)
                    {
                        date = ParseDate(GetString(cAuthor, "date"));
                    }
                }

                var split = message.Split('\n', 2);
                list.Add(new CommitItem(
                    Sha: sha,
                    Subject: split[0].Trim(),
                    Body: split.Length > 1 ? split[1].Trim() : null,
                    HtmlUrl: GetString(el, "html_url") ?? $"https://github.com/{repo}/commit/{sha}",
                    Date: date,
                    ParentCount: parentCount,
                    AuthorId: GetInt64(author, "id"),
                    AuthorLogin: GetString(author, "login") ?? string.Empty,
                    AvatarUrl: GetString(author, "avatar_url") ?? string.Empty,
                    ProfileUrl: GetString(author, "html_url") ?? string.Empty));
            }

            if (doc.RootElement.GetArrayLength() < 100)
            {
                break;
            }
        }

        return list;
    }

    private static async Task<List<IssueItem>> FetchCreditedIssuesAsync(HttpClient http, string repo)
    {
        var list = new List<IssueItem>();
        for (var page = 1; page <= 4; page++)
        {
            using var doc = await GetJsonAsync(http, $"https://api.github.com/repos/{repo}/issues?state=closed&per_page=100&page={page}");
            if (doc is null || doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            {
                break;
            }

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                if (el.TryGetProperty("pull_request", out _))
                {
                    continue;
                }

                var reason = GetString(el, "state_reason");
                if (string.Equals(reason, "not_planned", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!el.TryGetProperty("user", out var user) || user.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                list.Add(new IssueItem(
                    Number: GetInt32(el, "number"),
                    Title: GetString(el, "title") ?? string.Empty,
                    Body: GetString(el, "body"),
                    HtmlUrl: GetString(el, "html_url") ?? string.Empty,
                    CreatedAt: ParseDate(GetString(el, "created_at")),
                    ClosedAt: GetString(el, "closed_at") is { } closed ? ParseDate(closed) : null,
                    UserId: GetInt64(user, "id"),
                    UserLogin: GetString(user, "login") ?? string.Empty,
                    AvatarUrl: GetString(user, "avatar_url") ?? string.Empty,
                    ProfileUrl: GetString(user, "html_url") ?? string.Empty));
            }

            if (doc.RootElement.GetArrayLength() < 100)
            {
                break;
            }
        }

        return list;
    }

    private static async Task<string> ResolveDisplayNameAsync(HttpClient http, string login)
    {
        try
        {
            using var doc = await GetJsonAsync(http, $"https://api.github.com/users/{Uri.EscapeDataString(login)}");
            var name = doc is not null ? GetString(doc.RootElement, "name") : null;
            if (!string.IsNullOrWhiteSpace(name))
            {
                return name.Trim();
            }
        }
        catch (Exception)
        {
            // Fall back to login when rate-limited.
        }

        return login;
    }

    private static async Task<string?> DownloadAvatarAsync(HttpClient http, long uid, string avatarUrl, string avatarsDir)
    {
        var fileName = $"{uid.ToString(CultureInfo.InvariantCulture)}.png";
        var target = Path.Combine(avatarsDir, fileName);
        if (File.Exists(target) && new FileInfo(target).Length > 100)
        {
            return $"avatars/{fileName}";
        }

        try
        {
            var sep = avatarUrl.Contains('?', StringComparison.Ordinal) ? "&" : "?";
            var sizedUrl = $"{avatarUrl}{sep}s=128";
            var bytes = await http.GetByteArrayAsync(sizedUrl);
            if (bytes.Length > 100)
            {
                await File.WriteAllBytesAsync(target, bytes);
                return $"avatars/{fileName}";
            }
        }
        catch (Exception)
        {
            // Monogram fallback handles missing avatars cleanly.
        }

        return null;
    }

    private static async Task<JsonDocument?> GetJsonAsync(HttpClient http, string url)
    {
        for (var attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"  GitHub API {(int)response.StatusCode} for {url}");
                    return null;
                }

                await using var stream = await response.Content.ReadAsStreamAsync();
                return await JsonDocument.ParseAsync(stream);
            }
            catch (Exception ex) when (attempt < 3 && ex is HttpRequestException or IOException or TaskCanceledException)
            {
                await Task.Delay(attempt * 500);
            }
        }

        return null;
    }

    private static string? FindReleaseVersionForDate(List<ReleaseItem> releases, DateTimeOffset date)
    {
        foreach (var rel in releases)
        {
            if (rel.PublishedAt >= date)
            {
                return rel.TagName;
            }
        }

        return releases.Count > 0 ? releases[^1].TagName : null;
    }

    private static int? ExtractTrailingPrNumber(string subject)
    {
        var open = subject.LastIndexOf("(#", StringComparison.Ordinal);
        if (open < 0)
        {
            return null;
        }

        var close = subject.IndexOf(')', open + 2);
        if (close <= open + 2)
        {
            return null;
        }

        return int.TryParse(subject.AsSpan(open + 2, close - open - 2), NumberStyles.Integer, CultureInfo.InvariantCulture, out var num)
            ? num
            : null;
    }

    private static bool IsBot(string login, HashSet<string> excluded) =>
        string.IsNullOrWhiteSpace(login) || login.EndsWith("[bot]", StringComparison.OrdinalIgnoreCase) || excluded.Contains(login);

    private static string CleanTitle(string title)
    {
        var s = (title ?? string.Empty).Trim();
        return s.Length <= 88 ? s : string.Concat(s.AsSpan(0, 87).TrimEnd(), "…");
    }

    private static string? GetString(JsonElement el, string name) =>
        el.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String ? prop.GetString() : null;

    private static int GetInt32(JsonElement el, string name) =>
        el.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.Number ? prop.GetInt32() : 0;

    private static long GetInt64(JsonElement el, string name) =>
        el.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.Number ? prop.GetInt64() : 0L;

    private static DateTimeOffset ParseDate(string? raw) =>
        DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.ToUniversalTime()
            : DateTimeOffset.UtcNow;

    private sealed record ReleaseItem(string TagName, string Name, string? Body, string HtmlUrl, DateTimeOffset PublishedAt, long AuthorId, string AuthorLogin, string AvatarUrl, string ProfileUrl);
    private sealed record PrItem(int Number, string Title, string? Body, string HtmlUrl, string MergeCommitSha, DateTimeOffset MergedAt, int Additions, int Deletions, long UserId, string UserLogin, string AvatarUrl, string ProfileUrl);
    private sealed record CommitItem(string Sha, string Subject, string? Body, string HtmlUrl, DateTimeOffset Date, int ParentCount, long AuthorId, string AuthorLogin, string AvatarUrl, string ProfileUrl);
    private sealed record IssueItem(int Number, string Title, string? Body, string HtmlUrl, DateTimeOffset CreatedAt, DateTimeOffset? ClosedAt, long UserId, string UserLogin, string AvatarUrl, string ProfileUrl);
    private sealed record HighlightCandidate(int Priority, ContributorHighlight Highlight);

    private sealed class ContributorAccumulator(long githubUserId, string login, string avatarUrl, string profileUrl)
    {
        public long GithubUserId { get; } = githubUserId;
        public string Login { get; set; } = login;
        public string DisplayName { get; set; } = login;
        public string AvatarUrl { get; set; } = avatarUrl;
        public string? AvatarAsset { get; set; }
        public string ProfileUrl { get; } = profileUrl;
        public int CardNo { get; set; }
        public int MergedPrs { get; set; }
        public int DirectCommits { get; set; }
        public int Releases { get; set; }
        public int CreditedIssues { get; set; }
        public int Additions { get; set; }
        public int Deletions { get; set; }
        public int PrPoints { get; set; }
        public int DirectCommitPoints { get; set; }
        public DateTimeOffset FirstContributionAt { get; private set; } = DateTimeOffset.MaxValue;
        public DateTimeOffset LastContributionAt { get; private set; } = DateTimeOffset.MinValue;
        public List<HighlightCandidate> Highlights { get; } = [];

        public void RecordDate(DateTimeOffset at)
        {
            if (at < FirstContributionAt)
            {
                FirstContributionAt = at;
            }

            if (at > LastContributionAt)
            {
                LastContributionAt = at;
            }
        }

        public void AddHighlight(HighlightCandidate candidate) => Highlights.Add(candidate);
    }
}
