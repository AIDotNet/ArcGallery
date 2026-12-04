using System.Text;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>Weighted contribution scoring, tier classification, trilingual geek role titles, and dual-track personal
/// note sanitization for AIDotNet/TKCode.Arc.</summary>
public static class ContributorScoring
{
    public const int MaxAuthorNoteLength = 60;
    public const int MaxNonCodeBonusPoints = 12;

    /// <summary>Computes weighted points for a single merged PR based on Conventional Commit prefix and diff size.</summary>
    public static int ScoreMergedPr(string title, int additions, int deletions)
    {
        var lower = (title ?? string.Empty).Trim().ToLowerInvariant();
        var basePoints = lower.StartsWith("feat", StringComparison.Ordinal) || lower.StartsWith("perf", StringComparison.Ordinal)
            ? 14
            : lower.StartsWith("fix", StringComparison.Ordinal) || lower.StartsWith("refactor", StringComparison.Ordinal)
                ? 10
                : lower.StartsWith("docs", StringComparison.Ordinal) || lower.StartsWith("test", StringComparison.Ordinal)
                    ? 6
                    : lower.StartsWith("chore", StringComparison.Ordinal) || lower.StartsWith("ci", StringComparison.Ordinal) || lower.StartsWith("build", StringComparison.Ordinal)
                        ? 4
                        : 8;

        var churn = Math.Max(0, additions) + Math.Max(0, deletions);
        var magnitude = churn >= 1500 ? 8 : churn >= 500 ? 5 : churn >= 120 ? 3 : churn >= 30 ? 1 : 0;
        return basePoints + magnitude;
    }

    /// <summary>Computes weighted points for a direct non-merge commit on the default branch (excluding PR merges).</summary>
    public static int ScoreDirectCommit(string subject)
    {
        var lower = (subject ?? string.Empty).Trim().ToLowerInvariant();
        if (lower.StartsWith("feat", StringComparison.Ordinal) || lower.StartsWith("perf", StringComparison.Ordinal))
        {
            return 6;
        }

        if (lower.StartsWith("fix", StringComparison.Ordinal) || lower.StartsWith("refactor", StringComparison.Ordinal))
        {
            return 4;
        }

        if (lower.StartsWith("chore(release)", StringComparison.Ordinal) || lower.StartsWith("release", StringComparison.Ordinal))
        {
            return 2;
        }

        return 3;
    }

    /// <summary>Computes total weighted score with anti-farming caps on docs/issue-only points.</summary>
    public static int ComputeWeightedScore(int prPoints, int directCommitPoints, int releases, int creditedIssues)
    {
        var releasePoints = Math.Min(releases * 6, 48);
        var issuePoints = Math.Min(creditedIssues * 3, MaxNonCodeBonusPoints);
        var total = Math.Max(0, prPoints) + Math.Max(0, directCommitPoints) + releasePoints + issuePoints;
        return Math.Max(1, total);
    }

    /// <summary>Derives trilingual (English / Simplified Chinese / Traditional Chinese) geek titles from contribution profile.</summary>
    public static (string En, string Zh, string ZhTw) DeriveRoleTitle(int cardNo, string tier, ContributorStats stats)
    {
        if (cardNo == 1 && tier == ContributorTier.Obsidian)
        {
            return ("Founder · Arc Architect", "传奇 · 架构缔造者", "傳奇 · 架構締造者");
        }

        if (tier == ContributorTier.Obsidian)
        {
            if (stats.Releases >= 3)
            {
                return ("Legend · Core Maintainer", "传奇 · 核心维护者", "傳奇 · 核心維護者");
            }

            return ("Legend · Full-Stack Builder", "传奇 · 核心构建者", "傳奇 · 核心建構者");
        }

        if (tier == ContributorTier.Titanium)
        {
            if (stats.MergedPrs >= 3)
            {
                return ("Titanium · Component Crafter", "钛金 · 组件工匠", "鈦金 · 元件工匠");
            }

            if (stats.Commits >= 3)
            {
                return ("Titanium · Code Contributor", "钛金 · 代码贡献者", "鈦金 · 程式碼貢獻者");
            }

            return ("Titanium · Quality Guardian", "钛金 · 品质守护者", "鈦金 · 品質守護者");
        }

        if (stats.MergedPrs > 0 || stats.Commits > 0)
        {
            return ("Amber · Code Pioneer", "琥珀 · 代码先锋", "琥珀 · 程式碼先鋒");
        }

        return ("Amber · Issue Explorer", "琥珀 · 社区探路者", "琥珀 · 社群探路者");
    }

    /// <summary>Validates and normalizes an optional personal Author's Note (single line, ≤60 characters).</summary>
    public static string? SanitizeAuthorNote(string? note)
    {
        if (string.IsNullOrWhiteSpace(note))
        {
            return null;
        }

        var sb = new StringBuilder(Math.Min(note.Length, MaxAuthorNoteLength));
        var prevSpace = false;
        foreach (var ch in note.Trim())
        {
            if (char.IsControl(ch))
            {
                if (!prevSpace && sb.Length > 0)
                {
                    sb.Append(' ');
                    prevSpace = true;
                }

                continue;
            }

            if (char.IsWhiteSpace(ch))
            {
                if (!prevSpace)
                {
                    sb.Append(' ');
                    prevSpace = true;
                }
            }
            else
            {
                sb.Append(ch);
                prevSpace = false;
            }

            if (sb.Length >= MaxAuthorNoteLength)
            {
                break;
            }
        }

        var clean = sb.ToString().Trim();
        return clean.Length == 0 ? null : clean;
    }

    /// <summary>Cleans markdown noise from PR/issue summaries for crisp single-line card-back insights.</summary>
    public static string? ExtractInsight(string? body, int maxLength = 96)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        foreach (var rawLine in body.Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.Length < 12)
            {
                continue;
            }

            if (line.StartsWith('#') || line.StartsWith("```", StringComparison.Ordinal) || line.StartsWith("<!--", StringComparison.Ordinal)
                || line.StartsWith("![", StringComparison.Ordinal) || line.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                || line.StartsWith("---", StringComparison.Ordinal) || line.StartsWith("Co-authored-by:", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            line = line.TrimStart('-', '*', '>', ' ');
            line = line.Replace("**", string.Empty, StringComparison.Ordinal)
                       .Replace("__", string.Empty, StringComparison.Ordinal)
                       .Replace("`", string.Empty, StringComparison.Ordinal)
                       .Trim();
            if (line.Length < 12)
            {
                continue;
            }

            return line.Length <= maxLength ? line : string.Concat(line.AsSpan(0, maxLength - 1).TrimEnd(), "…");
        }

        return null;
    }
}
