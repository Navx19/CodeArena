using System.Collections.Generic;
using CodeArena.Models;

namespace CodeArena.Data
{
    public interface IDataService
    {
        Participant CurrentUser { get; set; }

        // Authentication
        Participant? Authenticate(string email, string password);

        // Participants
        List<Participant> GetParticipants();
        Participant? GetParticipantById(int id);
        bool AddParticipant(Participant participant);
        bool UpdateParticipant(Participant participant);
        bool DeleteParticipant(int id);

        // Contests
        List<Contest> GetContests();
        Contest? GetContestById(int id);
        bool AddContest(Contest contest, List<ContestProblem> problems);
        bool UpdateContest(Contest contest);
        bool DeleteContest(int id);

        // Problems
        List<Problem> GetProblems();
        List<Problem> GetProblemsForContest(int contestId);
        Problem? GetProblemById(int id);
        bool AddProblem(Problem problem);

        // Registrations
        List<Registration> GetRegistrations(int? contestId = null);
        bool RegisterParticipant(int participantId, int contestId);
        bool UpdateRegistrationStatus(int participantId, int contestId, string status);
        bool IsParticipantRegistered(int participantId, int contestId);

        // Submissions
        List<Submission> GetSubmissions(int? contestId = null, int? participantId = null);
        Submission SubmitSolution(int participantId, int contestId, int problemId, string language, string code);
        bool UpdateSubmissionVerdict(int submissionId, string verdict, double score);

        List<Announcement> GetAnnouncements(int? contestId = null);
        bool AddAnnouncement(Announcement announcement);
        bool UpdateAnnouncement(Announcement announcement);
        bool DeleteAnnouncement(int id);
        List<LeaderboardEntry> GetLeaderboard(int contestId, string? universityFilter = null, string? searchFilter = null);
        ParticipantStats GetParticipantStats(int participantId);
        AdminStats GetAdminStats();
    }
}
