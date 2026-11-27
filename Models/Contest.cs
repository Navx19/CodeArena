using System;

namespace CodeArena.Models
{
    /// <summary>
    /// Represents a Contest matching the Oracle schema:
    /// Contest(co_id, co_name, co_venue, co_start_time, co_end_date_time)
    /// </summary>
    public class Contest
    {
        public int CoId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        // Additional properties for UI and operations
        public string Description { get; set; } = string.Empty;
        public string RegistrationPolicy { get; set; } = "Open"; // "Open", "Invite only", "Closed"
        public string Status { get; set; } = "Open"; // "Live", "Open", "Draft", "Ended"
        public int RegistrationsCount { get; set; }
        public int ProblemsCount { get; set; }

        public string FormattedSchedule => $"{StartTime:dd MMM} • {StartTime:HH:mm}";

        public TimeSpan Duration => EndTime - StartTime;

        public bool IsLive
        {
            get
            {
                var now = DateTime.Now;
                return (now >= StartTime && now <= EndTime) || Status == "Live";
            }
        }
    }
}
