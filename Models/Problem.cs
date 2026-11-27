using System;

namespace CodeArena.Models
{
    /// <summary>
    /// Represents a Problem matching the Oracle schema:
    /// Problem(prb_id, prb_title, difficulty, time_limit, memory_limit)
    /// </summary>
    public class Problem
    {
        public int PrbId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Difficulty { get; set; } = "Medium"; // "Easy", "Medium", "Hard"
        public string TimeLimit { get; set; } = "1s";
        public string MemoryLimit { get; set; } = "256MB";

        // Problem content matching Contest Workspace UI
        public string LetterCode { get; set; } = "A";
        public string Statement { get; set; } = string.Empty;
        public string InputFormat { get; set; } = string.Empty;
        public string OutputFormat { get; set; } = string.Empty;
        public string SampleInput { get; set; } = string.Empty;
        public string SampleOutput { get; set; } = string.Empty;

        // Assigned points in the active contest context
        public int Points { get; set; } = 100;

        // User status in context: "Accepted", "Attempted", "Unsolved"
        public string UserStatus { get; set; } = "Unsolved";
    }

    /// <summary>
    /// Junction table matching Oracle schema:
    /// Contest_Problem(co_id, prb_id, points)
    /// </summary>
    public class ContestProblem
    {
        public int CoId { get; set; }
        public int PrbId { get; set; }
        public int Points { get; set; }
    }
}
