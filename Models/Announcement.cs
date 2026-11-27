using System;

namespace CodeArena.Models
{
  
    public class Announcement
    {
        public int AnId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; } = DateTime.Now;
        public int CoId { get; set; }

        // Additional properties for UI
        public string ContestName { get; set; } = string.Empty;
        public string Status { get; set; } = "Published"; // "Published", "Draft", "Scheduled"
        public bool NotifyParticipants { get; set; } = true;

        public string FormattedTime => $"{PublishDate:dd MMM yyyy, HH:mm}";
    }
}
