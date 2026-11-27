using System;
using System.Collections.Generic;

namespace CodeArena.Models
{
    /// <summary>
    /// Represents a Participant matching the Oracle schema:
    /// Participant(p_id, p_name, p_email, p_password, p_university)
    /// Participant_Mobile(p_id, mobile)
    /// </summary>
    public class Participant
    {
        public int PId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string University { get; set; } = string.Empty;
        public List<string> MobileNumbers { get; set; } = new List<string>();

        // System roles: "Participant", "Organizer", "Admin"
        public string Role { get; set; } = "Participant";

        // Status: "Active", "Blocked"
        public string Status { get; set; } = "Active";

        public string PrimaryMobile => MobileNumbers.Count > 0 ? MobileNumbers[0] : "";

        public string Initials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Name)) return "U";
                var parts = Name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                return $"{parts[0][0]}{parts[parts.Length - 1][0]}".ToUpper();
            }
        }
    }
}
