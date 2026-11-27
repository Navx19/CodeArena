using System;

namespace CodeArena.Models
{
    public class Registration
    {
        public int PId { get; set; }
        public int CoId { get; set; }
        public DateTime RegDate { get; set; } = DateTime.Now;
        public string RegStatus { get; set; } = "Approved"; 
        public string ParticipantName { get; set; } = string.Empty;
        public string ContestName { get; set; } = string.Empty;
    }
}
