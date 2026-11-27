using System;

namespace CodeArena.Models
{
    public class Submission
    {
        public int SId { get; set; }
        public DateTime STime { get; set; } = DateTime.Now;
        public string Language { get; set; } = "C#";
        public string Verdict { get; set; } = "Pending"; 
        public double Score { get; set; } = 0;
        public int PId { get; set; }
        public int CoId { get; set; }
        public int PrbId { get; set; }
        public string Code { get; set; } = string.Empty;
        public int AttemptNumber { get; set; } = 1;
        public string ParticipantName { get; set; } = string.Empty;
        public string ProblemTitle { get; set; } = string.Empty;
    }
}
