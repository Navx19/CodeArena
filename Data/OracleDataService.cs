using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Oracle.ManagedDataAccess.Client;
using CodeArena.Models;

namespace CodeArena.Data
{

    public class OracleDataService : IDataService
    {
        private static OracleDataService? _instance;
        public static OracleDataService Instance => _instance ??= new OracleDataService();

        public Participant CurrentUser { get; set; } = new Participant { PId = 1, Name = "Oracle User", Role = "Participant" };

        public OracleDataService()
        {
          
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(DatabaseConfig.ConnectionString);
        }

        
        public Participant? Authenticate(string email, string password)
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT p_id, p_name, p_email, p_password, p_university FROM Participant WHERE LOWER(p_email) = LOWER(:p_email) AND p_password = :p_password";
                
                var pEmail = cmd.CreateParameter();
                pEmail.ParameterName = ":p_email";
                pEmail.Value = email;
                cmd.Parameters.Add(pEmail);

                var pPass = cmd.CreateParameter();
                pPass.ParameterName = ":p_password";
                pPass.Value = password;
                cmd.Parameters.Add(pPass);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var user = new Participant
                    {
                        PId = Convert.ToInt32(reader["p_id"]),
                        Name = reader["p_name"]?.ToString() ?? "",
                        Email = reader["p_email"]?.ToString() ?? "",
                        Password = reader["p_password"]?.ToString() ?? "",
                        University = reader["p_university"]?.ToString() ?? "",
                        Role = Convert.ToInt32(reader["p_id"]) == 12 ? "Admin" : "Participant",
                        Status = "Active"
                    };
                    CurrentUser = user;
                    return user;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] Authenticate: {ex.Message}");
                throw;
            }

            return null;
        }

        public List<Participant> GetParticipants()
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT p.p_id, p.p_name, p.p_email, p.p_password, p.p_university, pm.mobile FROM Participant p LEFT JOIN Participant_Mobile pm ON p.p_id = pm.p_id ORDER BY p.p_id";

                var list = new Dictionary<int, Participant>();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["p_id"]);
                    if (!list.TryGetValue(id, out var part))
                    {
                        part = new Participant
                        {
                            PId = id,
                            Name = reader["p_name"]?.ToString() ?? "",
                            Email = reader["p_email"]?.ToString() ?? "",
                            Password = reader["p_password"]?.ToString() ?? "",
                            University = reader["p_university"]?.ToString() ?? "",
                            Role = id == 12 ? "Admin" : (id == 9 ? "Organizer" : "Participant"),
                            Status = "Active"
                        };
                        list[id] = part;
                    }

                    if (reader["mobile"] != DBNull.Value)
                    {
                        string mob = reader["mobile"].ToString() ?? "";
                        if (!string.IsNullOrEmpty(mob) && !part.MobileNumbers.Contains(mob))
                            part.MobileNumbers.Add(mob);
                    }
                }
                return new List<Participant>(list.Values);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] GetParticipants: {ex.Message}");
                throw;
            }
        }

        public Participant? GetParticipantById(int id)
        {
            return GetParticipants().Find(p => p.PId == id);
        }

        public bool AddParticipant(Participant participant)
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Participant (p_id, p_name, p_email, p_password, p_university) VALUES (:p_id, :p_name, :p_email, :p_password, :p_university)";

                participant.PId = GetNextId(conn, "participant");
                var id = cmd.CreateParameter();
                id.ParameterName = ":p_id";
                id.Value = participant.PId;
                cmd.Parameters.Add(id);

                var name = cmd.CreateParameter();
                name.ParameterName = ":p_name";
                name.Value = participant.Name;
                cmd.Parameters.Add(name);

                var email = cmd.CreateParameter();
                email.ParameterName = ":p_email";
                email.Value = participant.Email;
                cmd.Parameters.Add(email);

                var password = cmd.CreateParameter();
                password.ParameterName = ":p_password";
                password.Value = participant.Password;
                cmd.Parameters.Add(password);

                var university = cmd.CreateParameter();
                university.ParameterName = ":p_university";
                university.Value = participant.University;
                cmd.Parameters.Add(university);

                cmd.ExecuteNonQuery();

                foreach (var mobile in participant.MobileNumbers)
                {
                    using var mobileCmd = conn.CreateCommand();
                    mobileCmd.CommandText = "INSERT INTO Participant_Mobile (p_id, mobile) VALUES (:p_id, :mobile)";

                    var mobileId = mobileCmd.CreateParameter();
                    mobileId.ParameterName = ":p_id";
                    mobileId.Value = id.Value;
                    mobileCmd.Parameters.Add(mobileId);

                    var mobileValue = mobileCmd.CreateParameter();
                    mobileValue.ParameterName = ":mobile";
                    mobileValue.Value = mobile;
                    mobileCmd.Parameters.Add(mobileValue);

                    mobileCmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] AddParticipant: {ex.Message}");
                throw;
            }
        }

        private static int GetNextId(IDbConnection connection, string entity)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = entity.ToLowerInvariant() switch
            {
                "participant" => "SELECT NVL(MAX(p_id), 0) + 1 FROM Participant",
                "contest" => "SELECT NVL(MAX(co_id), 0) + 1 FROM Contest",
                "problem" => "SELECT NVL(MAX(prb_id), 0) + 1 FROM Problem",
                "announcement" => "SELECT NVL(MAX(an_id), 0) + 1 FROM Announcement",
                "submission" => "SELECT NVL(MAX(s_id), 0) + 1 FROM Submission",
                _ => throw new ArgumentException($"Unsupported Oracle ID entity: {entity}", nameof(entity))
            };
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void AddParameter(IDbCommand command, string name, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        private static Problem ReadProblem(IDataRecord reader, bool includePoints)
        {
            return new Problem
            {
                PrbId = Convert.ToInt32(reader["prb_id"]),
                Title = reader["prb_title"]?.ToString() ?? "",
                Difficulty = reader["difficulty"]?.ToString() ?? "Medium",
                TimeLimit = reader["time_limit"]?.ToString() ?? "1s",
                MemoryLimit = reader["memory_limit"]?.ToString() ?? "256MB",
                Points = includePoints && reader["points"] != DBNull.Value ? Convert.ToInt32(reader["points"]) : 100
            };
        }

        private static Submission ReadSubmission(IDataRecord reader)
        {
            return new Submission
            {
                SId = Convert.ToInt32(reader["s_id"]),
                STime = Convert.ToDateTime(reader["s_time"]),
                Language = reader["language"]?.ToString() ?? "",
                Verdict = reader["verdict"]?.ToString() ?? "Pending",
                Score = reader["s_score"] == DBNull.Value ? 0 : Convert.ToDouble(reader["s_score"]),
                PId = Convert.ToInt32(reader["p_id"]),
                CoId = Convert.ToInt32(reader["co_id"]),
                PrbId = Convert.ToInt32(reader["prb_id"]),
                ParticipantName = reader["p_name"]?.ToString() ?? "",
                ProblemTitle = reader["prb_title"]?.ToString() ?? ""
            };
        }

        private static Announcement ReadAnnouncement(IDataRecord reader)
        {
            return new Announcement
            {
                AnId = Convert.ToInt32(reader["an_id"]),
                Title = reader["an_title"]?.ToString() ?? "",
                Description = reader["an_description"]?.ToString() ?? "",
                PublishDate = Convert.ToDateTime(reader["an_publish_date"]),
                CoId = reader["co_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["co_id"]),
                ContestName = reader["co_name"]?.ToString() ?? ""
            };
        }

        public bool UpdateParticipant(Participant participant)
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Participant SET p_name = :p_name, p_email = :p_email, p_university = :p_university WHERE p_id = :p_id";
                AddParameter(cmd, ":p_name", participant.Name);
                AddParameter(cmd, ":p_email", participant.Email);
                AddParameter(cmd, ":p_university", participant.University);
                AddParameter(cmd, ":p_id", participant.PId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] UpdateParticipant: {ex.Message}");
                throw;
            }
        }

        public bool DeleteParticipant(int id)
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Participant_Mobile WHERE p_id = :p_id";
                AddParameter(cmd, ":p_id", id);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM Participant WHERE p_id = :p_id";
                AddParameter(cmd, ":p_id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] DeleteParticipant: {ex.Message}");
                throw;
            }
        }
        public List<Contest> GetContests()
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT co_id, co_name, co_venue, co_start_time, co_end_date_time FROM Contest ORDER BY co_start_time DESC";
                using var reader = cmd.ExecuteReader();
                var list = new List<Contest>();
                while (reader.Read())
                {
                    list.Add(new Contest
                    {
                        CoId = Convert.ToInt32(reader["co_id"]),
                        Name = reader["co_name"]?.ToString() ?? "",
                        Venue = reader["co_venue"]?.ToString() ?? "",
                        StartTime = Convert.ToDateTime(reader["co_start_time"]),
                        EndTime = Convert.ToDateTime(reader["co_end_date_time"]),
                        Status = "Open"
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] GetContests: {ex.Message}");
                throw;
            }
        }

        public Contest? GetContestById(int id) => GetContests().Find(c => c.CoId == id);

        public bool AddContest(Contest contest, List<ContestProblem> problems)
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Contest (co_id, co_name, co_venue, co_start_time, co_end_date_time) VALUES (:co_id, :co_name, :co_venue, :co_start_time, :co_end_date_time)";
                contest.CoId = GetNextId(conn, "contest");
                AddParameter(cmd, ":co_id", contest.CoId);
                AddParameter(cmd, ":co_name", contest.Name);
                AddParameter(cmd, ":co_venue", contest.Venue);
                AddParameter(cmd, ":co_start_time", contest.StartTime);
                AddParameter(cmd, ":co_end_date_time", contest.EndTime);
                cmd.ExecuteNonQuery();

                foreach (var problem in problems)
                {
                    using var problemCmd = conn.CreateCommand();
                    problemCmd.CommandText = "INSERT INTO Contest_Problem (co_id, prb_id, points) VALUES (:co_id, :prb_id, :points)";
                    AddParameter(problemCmd, ":co_id", contest.CoId);
                    AddParameter(problemCmd, ":prb_id", problem.PrbId);
                    AddParameter(problemCmd, ":points", problem.Points);
                    problemCmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] AddContest: {ex.Message}");
                throw;
            }
        }

        public bool UpdateContest(Contest contest)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Contest SET co_name = :co_name, co_venue = :co_venue, co_start_time = :co_start_time, co_end_date_time = :co_end_date_time WHERE co_id = :co_id";
            AddParameter(cmd, ":co_name", contest.Name);
            AddParameter(cmd, ":co_venue", contest.Venue);
            AddParameter(cmd, ":co_start_time", contest.StartTime);
            AddParameter(cmd, ":co_end_date_time", contest.EndTime);
            AddParameter(cmd, ":co_id", contest.CoId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteContest(int id)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Contest WHERE co_id = :co_id";
            AddParameter(cmd, ":co_id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Problem> GetProblems()
        {

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT prb_id, prb_title, difficulty, time_limit, memory_limit FROM Problem ORDER BY prb_id";
                using var reader = cmd.ExecuteReader();
                var list = new List<Problem>();
                while (reader.Read())
                {
                    list.Add(new Problem
                    {
                        PrbId = Convert.ToInt32(reader["prb_id"]),
                        Title = reader["prb_title"]?.ToString() ?? "",
                        Difficulty = reader["difficulty"]?.ToString() ?? "Medium",
                        TimeLimit = reader["time_limit"]?.ToString() ?? "1s",
                        MemoryLimit = reader["memory_limit"]?.ToString() ?? "256MB"
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] GetProblems: {ex.Message}");
                throw;
            }
        }

        public List<Problem> GetProblemsForContest(int contestId)
        {

            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT p.prb_id, p.prb_title, p.difficulty, p.time_limit, p.memory_limit, cp.points FROM Problem p JOIN Contest_Problem cp ON cp.prb_id = p.prb_id WHERE cp.co_id = :co_id ORDER BY p.prb_id";
            AddParameter(cmd, ":co_id", contestId);
            using var reader = cmd.ExecuteReader();
            var list = new List<Problem>();
            while (reader.Read())
            {
                list.Add(ReadProblem(reader, true));
            }
            return list;
        }

        public Problem? GetProblemById(int id) => GetProblems().Find(p => p.PrbId == id);

        public bool AddProblem(Problem problem)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Problem (prb_id, prb_title, difficulty, time_limit, memory_limit) VALUES (:prb_id, :prb_title, :difficulty, :time_limit, :memory_limit)";
            AddParameter(cmd, ":prb_id", GetNextId(conn, "problem"));
            AddParameter(cmd, ":prb_title", problem.Title);
            AddParameter(cmd, ":difficulty", problem.Difficulty);
            AddParameter(cmd, ":time_limit", problem.TimeLimit);
            AddParameter(cmd, ":memory_limit", problem.MemoryLimit);
            return cmd.ExecuteNonQuery() > 0;
        }
        public List<Registration> GetRegistrations(int? contestId = null)
        {

            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT r.p_id, r.co_id, r.reg_date, r.reg_status, p.p_name, c.co_name FROM Registration r JOIN Participant p ON p.p_id = r.p_id JOIN Contest c ON c.co_id = r.co_id";
            if (contestId.HasValue)
            {
                cmd.CommandText += " WHERE r.co_id = :co_id";
                AddParameter(cmd, ":co_id", contestId.Value);
            }
            cmd.CommandText += " ORDER BY r.reg_date DESC";

            using var reader = cmd.ExecuteReader();
            var list = new List<Registration>();
            while (reader.Read())
            {
                list.Add(new Registration
                {
                    PId = Convert.ToInt32(reader["p_id"]),
                    CoId = Convert.ToInt32(reader["co_id"]),
                    RegDate = Convert.ToDateTime(reader["reg_date"]),
                    RegStatus = reader["reg_status"]?.ToString() ?? "Pending",
                    ParticipantName = reader["p_name"]?.ToString() ?? "",
                    ContestName = reader["co_name"]?.ToString() ?? ""
                });
            }
            return list;
        }

        public bool RegisterParticipant(int participantId, int contestId)
        {

            if (IsParticipantRegistered(participantId, contestId))
                return true;

            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Registration (p_id, co_id, reg_date, reg_status) VALUES (:p_id, :co_id, SYSDATE, 'Approved')";
            AddParameter(cmd, ":p_id", participantId);
            AddParameter(cmd, ":co_id", contestId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateRegistrationStatus(int participantId, int contestId, string status)
        {
            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "pr_update_registration_status";

                var p1 = cmd.CreateParameter();
                p1.ParameterName = "p_participant_id";
                p1.Value = participantId;
                cmd.Parameters.Add(p1);

                var p2 = cmd.CreateParameter();
                p2.ParameterName = "p_contest_id";
                p2.Value = contestId;
                cmd.Parameters.Add(p2);

                var p3 = cmd.CreateParameter();
                p3.ParameterName = "p_new_status";
                p3.Value = status;
                cmd.Parameters.Add(p3);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] pr_update_registration_status: {ex.Message}");
                throw;
            }
        }

        public bool IsParticipantRegistered(int participantId, int contestId)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Registration WHERE p_id = :p_id AND co_id = :co_id";
            AddParameter(cmd, ":p_id", participantId);
            AddParameter(cmd, ":co_id", contestId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public List<Submission> GetSubmissions(int? contestId = null, int? participantId = null)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT s.s_id, s.s_time, s.language, s.verdict, s.s_score, s.p_id, s.co_id, s.prb_id, p.p_name, pr.prb_title FROM Submission s JOIN Participant p ON p.p_id = s.p_id JOIN Problem pr ON pr.prb_id = s.prb_id";
            var filters = new List<string>();
            if (contestId.HasValue)
            {
                filters.Add("s.co_id = :co_id");
                AddParameter(cmd, ":co_id", contestId.Value);
            }
            if (participantId.HasValue)
            {
                filters.Add("s.p_id = :p_id");
                AddParameter(cmd, ":p_id", participantId.Value);
            }
            if (filters.Count > 0)
                cmd.CommandText += " WHERE " + string.Join(" AND ", filters);
            cmd.CommandText += " ORDER BY s.s_time DESC";

            using var reader = cmd.ExecuteReader();
            var list = new List<Submission>();
            while (reader.Read())
            {
                list.Add(ReadSubmission(reader));
            }
            return list;
        }

        public Submission SubmitSolution(int participantId, int contestId, int problemId, string language, string code)
        {
        
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            int submissionId = GetNextId(conn, "submission");
            cmd.CommandText = "INSERT INTO Submission (s_id, s_time, language, verdict, s_score, p_id, co_id, prb_id) VALUES (:s_id, SYSTIMESTAMP, :language, 'Pending', 0, :p_id, :co_id, :prb_id)";
            AddParameter(cmd, ":s_id", submissionId);
            AddParameter(cmd, ":language", language);
            AddParameter(cmd, ":p_id", participantId);
            AddParameter(cmd, ":co_id", contestId);
            AddParameter(cmd, ":prb_id", problemId);
            cmd.ExecuteNonQuery();

            return new Submission
            {
                SId = submissionId,
                STime = DateTime.Now,
                Language = language,
                Verdict = "Pending",
                Score = 0,
                PId = participantId,
                CoId = contestId,
                PrbId = problemId,
                Code = code
            };
        }

        public List<Announcement> GetAnnouncements(int? contestId = null)
        {
            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT a.an_id, a.an_title, DBMS_LOB.SUBSTR(a.an_description, 4000, 1) AS an_description, a.an_publish_date, a.co_id, c.co_name FROM Announcement a LEFT JOIN Contest c ON c.co_id = a.co_id";
                if (contestId.HasValue)
                {
                    cmd.CommandText += " WHERE a.co_id = :co_id";
                    AddParameter(cmd, ":co_id", contestId.Value);
                }
                cmd.CommandText += " ORDER BY a.an_publish_date DESC";

                using var reader = cmd.ExecuteReader();
                var list = new List<Announcement>();
                while (reader.Read())
                {
                    list.Add(ReadAnnouncement(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] GetAnnouncements: {ex.Message}");
                throw;
            }
        }

        public bool AddAnnouncement(Announcement announcement)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Announcement (an_id, an_title, an_description, an_publish_date, co_id) VALUES (:an_id, :an_title, :an_description, :an_publish_date, :co_id)";
            AddParameter(cmd, ":an_id", GetNextId(conn, "announcement"));
            AddParameter(cmd, ":an_title", announcement.Title);
            AddParameter(cmd, ":an_description", announcement.Description);
            AddParameter(cmd, ":an_publish_date", announcement.PublishDate);
            AddParameter(cmd, ":co_id", announcement.CoId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateAnnouncement(Announcement announcement)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Announcement SET an_title = :an_title, an_description = :an_description, an_publish_date = :an_publish_date, co_id = :co_id WHERE an_id = :an_id";
            AddParameter(cmd, ":an_title", announcement.Title);
            AddParameter(cmd, ":an_description", announcement.Description);
            AddParameter(cmd, ":an_publish_date", announcement.PublishDate);
            AddParameter(cmd, ":co_id", announcement.CoId);
            AddParameter(cmd, ":an_id", announcement.AnId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteAnnouncement(int id)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Announcement WHERE an_id = :an_id";
            AddParameter(cmd, ":an_id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
 
        public List<LeaderboardEntry> GetLeaderboard(int contestId, string? universityFilter = null, string? searchFilter = null)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT p.p_id, p.p_name, p.p_university, COUNT(CASE WHEN UPPER(s.verdict) = 'ACCEPTED' THEN 1 END) AS solved_count, NVL(SUM(s.s_score), 0) AS total_score, MAX(s.s_time) AS last_submission FROM Participant p LEFT JOIN Submission s ON s.p_id = p.p_id AND s.co_id = :co_id";
            AddParameter(cmd, ":co_id", contestId);

            var filters = new List<string>();
            if (!string.IsNullOrWhiteSpace(universityFilter) && universityFilter != "All universities")
            {
                filters.Add("p.p_university = :university");
                AddParameter(cmd, ":university", universityFilter);
            }
            if (!string.IsNullOrWhiteSpace(searchFilter))
            {
                filters.Add("UPPER(p.p_name) LIKE UPPER(:search)");
                AddParameter(cmd, ":search", "%" + searchFilter + "%");
            }
            if (filters.Count > 0)
                cmd.CommandText += " WHERE " + string.Join(" AND ", filters);
            cmd.CommandText += " GROUP BY p.p_id, p.p_name, p.p_university ORDER BY total_score DESC, last_submission NULLS LAST";

            using var reader = cmd.ExecuteReader();
            var list = new List<LeaderboardEntry>();
            while (reader.Read())
            {
                list.Add(new LeaderboardEntry
                {
                    Rank = list.Count + 1,
                    ParticipantId = Convert.ToInt32(reader["p_id"]),
                    ParticipantName = reader["p_name"]?.ToString() ?? "",
                    University = reader["p_university"]?.ToString() ?? "",
                    SolvedCount = Convert.ToInt32(reader["solved_count"]),
                    TotalScore = Convert.ToDouble(reader["total_score"]),
                    LastSubmissionTime = reader["last_submission"] == DBNull.Value ? "" : Convert.ToDateTime(reader["last_submission"]).ToString("HH:mm:ss"),
                    IsCurrentUser = CurrentUser != null && Convert.ToInt32(reader["p_id"]) == CurrentUser.PId
                });
            }
            return list;
        }

        public ParticipantStats GetParticipantStats(int participantId)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT (SELECT COUNT(*) FROM Registration WHERE p_id = :p_id) AS registered_count, (SELECT COUNT(DISTINCT prb_id) FROM Submission WHERE p_id = :p_id AND UPPER(verdict) = 'ACCEPTED') AS solved_count, (SELECT COUNT(*) FROM Submission WHERE p_id = :p_id) AS submission_count, (SELECT COUNT(*) FROM Submission WHERE p_id = :p_id AND UPPER(verdict) = 'ACCEPTED') AS accepted_count FROM dual";
            AddParameter(cmd, ":p_id", participantId);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return new ParticipantStats();

            int registered = Convert.ToInt32(reader["registered_count"]);
            int solved = Convert.ToInt32(reader["solved_count"]);
            int submissions = Convert.ToInt32(reader["submission_count"]);
            int accepted = Convert.ToInt32(reader["accepted_count"]);
            string percentage = submissions == 0 ? "0% accepted" : $"{accepted * 100 / submissions}% accepted";

            return new ParticipantStats
            {
                RegisteredCount = registered,
                SolvedCount = solved,
                SubmissionsCount = submissions,
                BestRank = "N/A",
                SolvedPercentage = percentage,
                SubmissionsTrend = "",
                BestRankSubtitle = ""
            };
        }

        public AdminStats GetAdminStats()
        {
            using var conn = CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT (SELECT COUNT(*) FROM Contest WHERE co_end_date_time >= SYSTIMESTAMP) AS active_contests, (SELECT COUNT(*) FROM Participant) AS participants_count, (SELECT COUNT(*) FROM Submission) AS submissions_count, (SELECT COUNT(*) FROM Problem) AS problems_count, (SELECT COUNT(*) FROM Contest WHERE co_start_time <= SYSTIMESTAMP AND co_end_date_time >= SYSTIMESTAMP) AS live_contests FROM dual";
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return new AdminStats();

            return new AdminStats
            {
                ActiveContests = Convert.ToInt32(reader["active_contests"]),
                ParticipantsCount = Convert.ToInt32(reader["participants_count"]),
                SubmissionsCount = Convert.ToInt32(reader["submissions_count"]),
                ProblemsCount = Convert.ToInt32(reader["problems_count"]),
                ActiveSubtitle = $"{Convert.ToInt32(reader["live_contests"])} live now",
                ParticipantsSubtitle = "",
                SubmissionsSubtitle = "",
                ProblemsSubtitle = ""
            };
        }

        public bool UpdateSubmissionVerdict(int submissionId, string verdict, double score)
        {
            if (string.IsNullOrWhiteSpace(verdict))
                throw new ArgumentException("Verdict is required.", nameof(verdict));

            try
            {
                using var conn = CreateConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Submission SET verdict = :verdict, s_score = :score WHERE s_id = :s_id";
                AddParameter(cmd, ":verdict", verdict);
                AddParameter(cmd, ":score", score);
                AddParameter(cmd, ":s_id", submissionId);
                return cmd.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Oracle Error] UpdateSubmissionVerdict: {ex.Message}");
                throw;
            }
        }
    }
}
