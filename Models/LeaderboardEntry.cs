using System;

namespace CodeArena.Models
{
    /// <summary>
    /// Represents an entry in the Live Leaderboard matching Figma Screen 4.
    /// Calculated dynamically from Submission scores and times.
    /// </summary>
    public class LeaderboardEntry
    {
        public int Rank { get; set; }
        public int ParticipantId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string University { get; set; } = string.Empty;
        public int SolvedCount { get; set; }
        public double TotalScore { get; set; }
        public string LastSubmissionTime { get; set; } = string.Empty;
        public bool IsCurrentUser { get; set; }

        public string Initials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ParticipantName)) return "U";
                var parts = ParticipantName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                return $"{parts[0][0]}{parts[parts.Length - 1][0]}".ToUpper();
            }
        }
    }

    /// <summary>
    /// Dashboard stats for Participant Dashboard (Figma Screen 2)
    /// </summary>
    public class ParticipantStats
    {
        public int RegisteredCount { get; set; } = 4;
        public int SolvedCount { get; set; } = 18;
        public int SubmissionsCount { get; set; } = 31;
        public string BestRank { get; set; } = "#12";
        public string SolvedPercentage { get; set; } = "72% accepted";
        public string SubmissionsTrend { get; set; } = "+6 this week";
        public string BestRankSubtitle { get; set; } = "AIUB Spring";
    }

    /// <summary>
    /// Admin metrics for Admin Dashboard (Figma Screen 5)
    /// </summary>
    public class AdminStats
    {
        public int ActiveContests { get; set; } = 2;
        public int ParticipantsCount { get; set; } = 284;
        public int SubmissionsCount { get; set; } = 1842;
        public int ProblemsCount { get; set; } = 36;
        public string ActiveSubtitle { get; set; } = "1 live now";
        public string ParticipantsSubtitle { get; set; } = "+24 this week";
        public string SubmissionsSubtitle { get; set; } = "68% accepted";
        public string ProblemsSubtitle { get; set; } = "Across 6 contests";
    }
}
