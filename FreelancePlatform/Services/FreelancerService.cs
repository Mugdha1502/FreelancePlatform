using System;
using System.Collections.Generic;
using System.Data;
using FreelancePlatform.Data;
using System.Data.SQLite;

namespace FreelancePlatform.Services
{
    public class FreelancerService
    {
        private readonly Database database =
            new Database();


        // ============================================================
        // GET FREELANCER ID USING LOGGED-IN USER ID
        // ============================================================
        public int GetFreelancerId(int userId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT FreelancerId
                FROM Freelancers
                WHERE UserId = @UserId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

            object? result =
                command.ExecuteScalar();

            if (result != null &&
                result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            return 0;
        }


        // ============================================================
        // GET ALL FREELANCERS
        // ============================================================
        public DataTable GetAllFreelancers()
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    F.FreelancerId,
                    U.FullName AS Name,
                    F.Expertise,

                    IFNULL(
                        group_concat(S.SkillName, ', '),
                        'No skills added'
                    ) AS Skills,

                    U.Email

                FROM Freelancers F

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                LEFT JOIN FreelancerSkills FS
                    ON F.FreelancerId = FS.FreelancerId

                LEFT JOIN Skills S
                    ON FS.SkillId = S.SkillId

                GROUP BY
                    F.FreelancerId,
                    U.FullName,
                    F.Expertise,
                    U.Email

                ORDER BY U.FullName;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // SEARCH FREELANCERS
        // ============================================================
        public DataTable SearchFreelancers(
            string searchText)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    F.FreelancerId,
                    U.FullName AS Name,
                    F.Expertise,

                    IFNULL(
                        group_concat(S.SkillName, ', '),
                        'No skills added'
                    ) AS Skills,

                    U.Email

                FROM Freelancers F

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                LEFT JOIN FreelancerSkills FS
                    ON F.FreelancerId =
                       FS.FreelancerId

                LEFT JOIN Skills S
                    ON FS.SkillId = S.SkillId

                WHERE
                    U.FullName LIKE @Search
                    OR F.Expertise LIKE @Search
                    OR S.SkillName LIKE @Search

                GROUP BY
                    F.FreelancerId,
                    U.FullName,
                    F.Expertise,
                    U.Email

                ORDER BY U.FullName;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Search",
                "%" + searchText + "%"
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET ONE FREELANCER PROFILE
        // ============================================================
        public DataRow? GetFreelancerById(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    F.FreelancerId,
                    U.FullName,
                    U.Email,
                    F.Bio,
                    F.Expertise,
                    F.Interests,

                    IFNULL(
                        group_concat(S.SkillName, ', '),
                        'No skills added'
                    ) AS Skills

                FROM Freelancers F

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                LEFT JOIN FreelancerSkills FS
                    ON F.FreelancerId =
                       FS.FreelancerId

                LEFT JOIN Skills S
                    ON FS.SkillId = S.SkillId

                WHERE
                    F.FreelancerId =
                    @FreelancerId

                GROUP BY
                    F.FreelancerId,
                    U.FullName,
                    U.Email,
                    F.Bio,
                    F.Expertise,
                    F.Interests;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                return table.Rows[0];
            }

            return null;
        }


        // ============================================================
        // GET ALL AVAILABLE SKILLS
        // ============================================================
        public DataTable GetAllSkills()
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    SkillId,
                    SkillName,
                    Category,
                    ProficiencyLevel

                FROM Skills

                ORDER BY SkillName;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET SKILLS SELECTED BY ONE FREELANCER
        // ============================================================
        public DataTable GetFreelancerSkills(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    S.SkillId,
                    S.SkillName,
                    S.Category,
                    S.ProficiencyLevel

                FROM FreelancerSkills FS

                INNER JOIN Skills S
                    ON FS.SkillId = S.SkillId

                WHERE
                    FS.FreelancerId =
                    @FreelancerId

                ORDER BY S.SkillName;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // UPDATE FREELANCER PROFILE INFORMATION
        // ============================================================
        public bool UpdateFreelancerProfile(
            int freelancerId,
            string bio,
            string expertise,
            string interests)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                UPDATE Freelancers

                SET
                    Bio = @Bio,
                    Expertise = @Expertise,
                    Interests = @Interests

                WHERE
                    FreelancerId =
                    @FreelancerId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Bio",
                bio
            );

            command.Parameters.AddWithValue(
                "@Expertise",
                expertise
            );

            command.Parameters.AddWithValue(
                "@Interests",
                interests
            );

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            int rowsAffected =
                command.ExecuteNonQuery();

            return rowsAffected > 0;
        }


        // ============================================================
        // SAVE FREELANCER SKILLS
        // ============================================================
        public bool SaveFreelancerSkills(
            int freelancerId,
            List<int> skillIds)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            using SQLiteTransaction transaction =
                connection.BeginTransaction();

            try
            {
                string deleteQuery = @"
                    DELETE FROM FreelancerSkills
                    WHERE FreelancerId =
                          @FreelancerId;
                ";

                using SQLiteCommand deleteCommand =
                    new SQLiteCommand(
                        deleteQuery,
                        connection,
                        transaction
                    );

                deleteCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                deleteCommand.ExecuteNonQuery();


                if (skillIds != null)
                {
                    string insertQuery = @"
                        INSERT INTO FreelancerSkills
                        (
                            FreelancerId,
                            SkillId
                        )
                        VALUES
                        (
                            @FreelancerId,
                            @SkillId
                        );
                    ";

                    foreach (int skillId in skillIds)
                    {
                        using SQLiteCommand insertCommand =
                            new SQLiteCommand(
                                insertQuery,
                                connection,
                                transaction
                            );

                        insertCommand.Parameters.AddWithValue(
                            "@FreelancerId",
                            freelancerId
                        );

                        insertCommand.Parameters.AddWithValue(
                            "@SkillId",
                            skillId
                        );

                        insertCommand.ExecuteNonQuery();
                    }
                }

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // ============================================================
        // UPDATE PROFILE AND SKILLS TOGETHER
        // ============================================================
        public bool UpdateProfileAndSkills(
            int freelancerId,
            string bio,
            string expertise,
            string interests,
            List<int> skillIds)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            using SQLiteTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // ----------------------------------------------------
                // 1. UPDATE PROFILE
                // ----------------------------------------------------
                string profileQuery = @"
                    UPDATE Freelancers

                    SET
                        Bio = @Bio,
                        Expertise = @Expertise,
                        Interests = @Interests

                    WHERE
                        FreelancerId =
                        @FreelancerId;
                ";

                using SQLiteCommand profileCommand =
                    new SQLiteCommand(
                        profileQuery,
                        connection,
                        transaction
                    );

                profileCommand.Parameters.AddWithValue(
                    "@Bio",
                    bio
                );

                profileCommand.Parameters.AddWithValue(
                    "@Expertise",
                    expertise
                );

                profileCommand.Parameters.AddWithValue(
                    "@Interests",
                    interests
                );

                profileCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                int rowsAffected =
                    profileCommand.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    transaction.Rollback();

                    return false;
                }


                // ----------------------------------------------------
                // 2. DELETE OLD SKILLS
                // ----------------------------------------------------
                string deleteSkillsQuery = @"
                    DELETE FROM FreelancerSkills
                    WHERE FreelancerId =
                          @FreelancerId;
                ";

                using SQLiteCommand deleteSkillsCommand =
                    new SQLiteCommand(
                        deleteSkillsQuery,
                        connection,
                        transaction
                    );

                deleteSkillsCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                deleteSkillsCommand.ExecuteNonQuery();


                // ----------------------------------------------------
                // 3. INSERT NEW SKILLS
                // ----------------------------------------------------
                if (skillIds != null)
                {
                    string insertSkillQuery = @"
                        INSERT INTO FreelancerSkills
                        (
                            FreelancerId,
                            SkillId
                        )
                        VALUES
                        (
                            @FreelancerId,
                            @SkillId
                        );
                    ";

                    foreach (int skillId in skillIds)
                    {
                        using SQLiteCommand skillCommand =
                            new SQLiteCommand(
                                insertSkillQuery,
                                connection,
                                transaction
                            );

                        skillCommand.Parameters.AddWithValue(
                            "@FreelancerId",
                            freelancerId
                        );

                        skillCommand.Parameters.AddWithValue(
                            "@SkillId",
                            skillId
                        );

                        skillCommand.ExecuteNonQuery();
                    }
                }

                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // ============================================================
        // GET ALL AVAILABLE / OPEN PROJECTS
        // ALL PROJECTS OPTION
        // ALSO CALCULATES SKILL MATCH
        // ============================================================
        public DataTable GetAvailableProjects(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted,

                    IFNULL(
                        group_concat(
                            S.SkillName,
                            ', '
                        ),
                        'No skills specified'
                    ) AS RequiredSkills,

                    COUNT(
                        DISTINCT FS.SkillId
                    ) AS MatchingSkills,

                    COUNT(
                        DISTINCT PS.SkillId
                    ) AS RequiredSkillCount

                FROM Projects P

                LEFT JOIN ProjectSkills PS
                    ON P.ProjectId =
                       PS.ProjectId

                LEFT JOIN Skills S
                    ON PS.SkillId =
                       S.SkillId

                LEFT JOIN FreelancerSkills FS
                    ON PS.SkillId =
                       FS.SkillId
                    AND FS.FreelancerId =
                        @FreelancerId

                WHERE
                    P.Status = 'Open'

                GROUP BY
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted

                ORDER BY
                    P.DatePosted DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET PROJECTS MATCHING FREELANCER SKILLS
        // RECOMMENDED FOR ME OPTION
        // ============================================================
        public DataTable GetMatchingProjects(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted,

                    group_concat(
                        S.SkillName,
                        ', '
                    ) AS RequiredSkills,

                    COUNT(
                        DISTINCT FS.SkillId
                    ) AS MatchingSkills,

                    COUNT(
                        DISTINCT PS.SkillId
                    ) AS RequiredSkillCount

                FROM Projects P

                INNER JOIN ProjectSkills PS
                    ON P.ProjectId =
                       PS.ProjectId

                INNER JOIN Skills S
                    ON PS.SkillId =
                       S.SkillId

                LEFT JOIN FreelancerSkills FS
                    ON PS.SkillId =
                       FS.SkillId
                    AND FS.FreelancerId =
                        @FreelancerId

                WHERE
                    P.Status = 'Open'

                GROUP BY
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted

                HAVING
                    COUNT(
                        DISTINCT FS.SkillId
                    ) > 0

                ORDER BY
                    MatchingSkills DESC,
                    P.DatePosted DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // SEARCH ALL AVAILABLE PROJECTS
        // ALSO CALCULATES SKILL MATCH
        // ============================================================
        public DataTable SearchAvailableProjects(
            int freelancerId,
            string searchText)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted,

                    IFNULL(
                        group_concat(
                            S.SkillName,
                            ', '
                        ),
                        'No skills specified'
                    ) AS RequiredSkills,

                    COUNT(
                        DISTINCT FS.SkillId
                    ) AS MatchingSkills,

                    COUNT(
                        DISTINCT PS.SkillId
                    ) AS RequiredSkillCount

                FROM Projects P

                LEFT JOIN ProjectSkills PS
                    ON P.ProjectId =
                       PS.ProjectId

                LEFT JOIN Skills S
                    ON PS.SkillId =
                       S.SkillId

                LEFT JOIN FreelancerSkills FS
                    ON PS.SkillId =
                       FS.SkillId
                    AND FS.FreelancerId =
                        @FreelancerId

                WHERE
                    P.Status = 'Open'

                    AND
                    (
                        P.Title LIKE @Search
                        OR
                        P.Description LIKE @Search
                    )

                GROUP BY
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted

                ORDER BY
                    P.DatePosted DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            command.Parameters.AddWithValue(
                "@Search",
                "%" + searchText + "%"
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // SEARCH PROJECTS MATCHING FREELANCER SKILLS
        // ============================================================
        public DataTable SearchMatchingProjects(
            int freelancerId,
            string searchText)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted,

                    group_concat(
                        S.SkillName,
                        ', '
                    ) AS RequiredSkills,

                    COUNT(
                        DISTINCT FS.SkillId
                    ) AS MatchingSkills,

                    COUNT(
                        DISTINCT PS.SkillId
                    ) AS RequiredSkillCount

                FROM Projects P

                INNER JOIN ProjectSkills PS
                    ON P.ProjectId =
                       PS.ProjectId

                INNER JOIN Skills S
                    ON PS.SkillId =
                       S.SkillId

                LEFT JOIN FreelancerSkills FS
                    ON PS.SkillId =
                       FS.SkillId
                    AND FS.FreelancerId =
                        @FreelancerId

                WHERE
                    P.Status = 'Open'

                    AND
                    (
                        P.Title LIKE @Search
                        OR
                        P.Description LIKE @Search
                    )

                GROUP BY
                    P.ProjectId,
                    P.Title,
                    P.Description,
                    P.Budget,
                    P.Deadline,
                    P.DatePosted

                HAVING
                    COUNT(
                        DISTINCT FS.SkillId
                    ) > 0

                ORDER BY
                    MatchingSkills DESC,
                    P.DatePosted DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            command.Parameters.AddWithValue(
                "@Search",
                "%" + searchText + "%"
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET ONE PROJECT FOR FREELANCER
        // ============================================================
        public DataRow? GetProjectById(
            int projectId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    ProjectId,
                    ClientId,
                    Title,
                    Description,
                    Budget,
                    Deadline,
                    DatePosted,
                    Status

                FROM Projects

                WHERE
                    ProjectId = @ProjectId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                return table.Rows[0];
            }

            return null;
        }


        // ============================================================
        // GET RECENT AVAILABLE PROJECTS
        // ============================================================
        public DataTable GetRecentAvailableProjects()
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    ProjectId,
                    Title,
                    Budget,
                    Deadline,
                    DatePosted

                FROM Projects

                WHERE
                    Status = 'Open'

                ORDER BY
                    DatePosted DESC

                LIMIT 5;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // CHECK WHETHER FREELANCER ALREADY SUBMITTED PROPOSAL
        // ============================================================
        public bool ProposalAlreadyExists(
            int projectId,
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)

                FROM Proposals

                WHERE
                    ProjectId = @ProjectId
                    AND
                    FreelancerId = @FreelancerId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId
            );

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            int count =
                Convert.ToInt32(
                    command.ExecuteScalar()
                );

            return count > 0;
        }


        // ============================================================
        // SUBMIT PROPOSAL
        // ============================================================
        public bool SubmitProposal(
            int projectId,
            int freelancerId,
            decimal proposedAmount,
            string proposalMessage,
            DateTime estimatedCompletionDate)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                INSERT INTO Proposals
                (
                    ProjectId,
                    FreelancerId,
                    ProposedAmount,
                    ProposalMessage,
                    EstimatedCompletionDate,
                    SubmissionDate,
                    Status
                )
                VALUES
                (
                    @ProjectId,
                    @FreelancerId,
                    @ProposedAmount,
                    @ProposalMessage,
                    @EstimatedCompletionDate,
                    @SubmissionDate,
                    @Status
                );
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId
            );

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            command.Parameters.AddWithValue(
                "@ProposedAmount",
                proposedAmount
            );

            command.Parameters.AddWithValue(
                "@ProposalMessage",
                proposalMessage
            );

            command.Parameters.AddWithValue(
                "@EstimatedCompletionDate",
                estimatedCompletionDate
            );

            command.Parameters.AddWithValue(
                "@SubmissionDate",
                DateTime.Now
            );

            command.Parameters.AddWithValue(
                "@Status",
                "Pending"
            );

            int rowsAffected =
                command.ExecuteNonQuery();

            return rowsAffected > 0;
        }


        // ============================================================
        // GET MY PROPOSALS
        // ============================================================
        public DataTable GetMyProposals(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PR.ProposalId,
                    PR.ProjectId,

                    P.Title,

                    PR.ProposedAmount,
                    PR.EstimatedCompletionDate,
                    PR.SubmissionDate,
                    PR.Status

                FROM Proposals PR

                INNER JOIN Projects P
                    ON PR.ProjectId =
                       P.ProjectId

                WHERE
                    PR.FreelancerId =
                    @FreelancerId

                ORDER BY
                    PR.SubmissionDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET PROPOSAL BY ID
        // ============================================================
        public DataRow? GetProposalById(
            int proposalId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PR.ProposalId,
                    PR.FreelancerId,
                    PR.ProjectId,

                    P.Title AS ProjectTitle,

                    PR.ProposedAmount,
                    PR.ProposalMessage,
                    PR.EstimatedCompletionDate,
                    PR.SubmissionDate,
                    PR.Status

                FROM Proposals PR

                INNER JOIN Projects P
                    ON PR.ProjectId =
                       P.ProjectId

                WHERE
                    PR.ProposalId =
                    @ProposalId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ProposalId",
                proposalId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                return table.Rows[0];
            }

            return null;
        }


        // ============================================================
        // GET PROPOSAL DETAILS
        // ============================================================
        public DataRow? GetProposalDetails(
            int proposalId)
        {
            return GetProposalById(
                proposalId
            );
        }

        // ============================================================
        // GET ONGOING PROJECTS
        // ============================================================
        public DataTable GetOngoingProjects(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
        SELECT
            PA.AssignmentId,
            P.ProjectId,
            P.Title,

            U.FullName AS ClientName,

            PA.AgreedAmount,
            PA.StartDate,
            PA.AgreedDeadline,
            PA.ProgressPercentage,
            PA.Status

        FROM ProjectAssignments PA

        INNER JOIN Projects P
            ON PA.ProjectId =
               P.ProjectId

        INNER JOIN Clients C
            ON P.ClientId =
               C.ClientId

        INNER JOIN Users U
            ON C.UserId =
               U.UserId

        WHERE
            PA.FreelancerId =
            @FreelancerId

            AND

            PA.Status = 'Ongoing'

        ORDER BY
            PA.StartDate DESC;
    ";

            using SQLiteCommand command =
                new SQLiteCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET ONGOING PROJECT DETAILS
        // ============================================================
        public DataRow? GetOngoingProjectDetails(int projectId, int freelancerId)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"SELECT PA.AssignmentId, PA.ProjectId, PA.FreelancerId,
                                    P.Title AS ProjectTitle, P.Description,
                                    U.FullName AS ClientName,
                                    PA.AgreedAmount, PA.AssignedDate, PA.StartDate,
                                    PA.AgreedDeadline, PA.ProgressPercentage, PA.Status
                             FROM ProjectAssignments PA
                             INNER JOIN Projects P ON PA.ProjectId = P.ProjectId
                             INNER JOIN Clients C ON P.ClientId = C.ClientId
                             INNER JOIN Users U ON C.UserId = U.UserId
                             WHERE PA.ProjectId = @ProjectId
                               AND PA.FreelancerId = @FreelancerId
                               AND PA.Status = 'Ongoing';";

            using SQLiteCommand command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@ProjectId", projectId);
            command.Parameters.AddWithValue("@FreelancerId", freelancerId);

            using SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);

            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }


        // ============================================================
        // UPDATE PROJECT PROGRESS
        // ============================================================
        public bool UpdateProjectProgress(int assignmentId, int freelancerId, int progressPercentage)
        {
            if (progressPercentage < 0 || progressPercentage > 100)
                return false;

            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"UPDATE ProjectAssignments
                             SET ProgressPercentage = @ProgressPercentage
                             WHERE AssignmentId = @AssignmentId
                               AND FreelancerId = @FreelancerId
                               AND Status = 'Ongoing';";

            using SQLiteCommand command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@ProgressPercentage", progressPercentage);
            command.Parameters.AddWithValue("@AssignmentId", assignmentId);
            command.Parameters.AddWithValue("@FreelancerId", freelancerId);

            return command.ExecuteNonQuery() > 0;
        }


        // ============================================================
        // MARK PROJECT AS COMPLETED
        // ============================================================
        public bool MarkProjectAsCompleted(int assignmentId, int projectId, int freelancerId)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();
            using SQLiteTransaction transaction = connection.BeginTransaction();

            try
            {
                string assignmentQuery = @"UPDATE ProjectAssignments
                                           SET ProgressPercentage = 100,
                                               Status = 'Completed',
                                               CompletionDate = @Now
                                           WHERE AssignmentId = @AssignmentId
                                             AND ProjectId = @ProjectId
                                             AND FreelancerId = @FreelancerId
                                             AND Status = 'Ongoing';";

                using SQLiteCommand assignmentCommand =
                    new SQLiteCommand(assignmentQuery, connection, transaction);

                assignmentCommand.Parameters.AddWithValue("@AssignmentId", assignmentId);
                assignmentCommand.Parameters.AddWithValue("@ProjectId", projectId);
                assignmentCommand.Parameters.AddWithValue("@FreelancerId", freelancerId);
                assignmentCommand.Parameters.AddWithValue("@Now", DateTime.Now);

                if (assignmentCommand.ExecuteNonQuery() == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                string projectQuery = @"UPDATE Projects
                                        SET Status = 'Completed'
                                        WHERE ProjectId = @ProjectId;";

                using SQLiteCommand projectCommand =
                    new SQLiteCommand(projectQuery, connection, transaction);

                projectCommand.Parameters.AddWithValue("@ProjectId", projectId);

                if (projectCommand.ExecuteNonQuery() == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // ============================================================
        // GET COMPLETED PROJECTS
        // ============================================================
        public DataTable GetCompletedProjects(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PA.AssignmentId,
                    P.ProjectId,
                    P.Title,
                    P.Budget,
                    PA.StartDate,
                    PA.CompletionDate,
                    PA.Status

                FROM ProjectAssignments PA

                INNER JOIN Projects P
                    ON PA.ProjectId =
                       P.ProjectId

                WHERE
                    PA.FreelancerId =
                    @FreelancerId

                    AND
                    PA.Status = 'Completed'

                ORDER BY
                    PA.CompletionDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET FREELANCER PORTFOLIO
        // ============================================================
        public DataTable GetPortfolio(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PI.PortfolioItemId,
                    PI.Title,
                    PI.Description,
                    PI.ProjectUrl,
                    PI.CompletionDate

                FROM Portfolios PF

                INNER JOIN PortfolioItems PI
                    ON PF.PortfolioId =
                       PI.PortfolioId

                WHERE
                    PF.FreelancerId =
                    @FreelancerId

                ORDER BY
                    PI.CompletionDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // GET OR CREATE PORTFOLIO ID
        // ============================================================
        // Each freelancer has one portfolio.
        // If the freelancer does not have a portfolio yet,
        // this method automatically creates one.
        // ============================================================
        private int GetOrCreatePortfolioId(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();


            // --------------------------------------------------------
            // 1. CHECK WHETHER PORTFOLIO ALREADY EXISTS
            // --------------------------------------------------------
            string checkQuery = @"
                SELECT PortfolioId

                FROM Portfolios

                WHERE FreelancerId =
                      @FreelancerId;
            ";

            using (
                SQLiteCommand checkCommand =
                    new SQLiteCommand(
                        checkQuery,
                        connection
                    )
            )
            {
                checkCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                object? result =
                    checkCommand.ExecuteScalar();

                if (
                    result != null &&
                    result != DBNull.Value
                )
                {
                    return Convert.ToInt32(
                        result
                    );
                }
            }


            // --------------------------------------------------------
            // 2. CREATE PORTFOLIO IF IT DOES NOT EXIST
            // --------------------------------------------------------
            string insertQuery = @"
                INSERT INTO Portfolios
                (
                    FreelancerId,
                    Title,
                    Description,
                    LastUpdated
                )
                VALUES
                (
                    @FreelancerId,
                    @Title,
                    @Description,
                    @Now
                );

                SELECT last_insert_rowid();
            ";

            using SQLiteCommand insertCommand =
                new SQLiteCommand(
                    insertQuery,
                    connection
                );

            insertCommand.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            insertCommand.Parameters.AddWithValue(
                "@Title",
                "My Portfolio"
            );

            insertCommand.Parameters.AddWithValue(
                "@Description",
                "Freelancer portfolio"
            );

            insertCommand.Parameters.AddWithValue(
                "@Now",
                DateTime.Now
            );

            object? portfolioResult =
                insertCommand.ExecuteScalar();

            if (
                portfolioResult == null ||
                portfolioResult == DBNull.Value
            )
            {
                throw new Exception(
                    "Unable to create freelancer portfolio."
                );
            }

            return Convert.ToInt32(
                portfolioResult
            );
        }


        // ============================================================
        // ADD PORTFOLIO ITEM
        // ============================================================
        public bool AddPortfolioItem(
            int freelancerId,
            string title,
            string description,
            string projectUrl,
            DateTime completionDate)
        {
            int portfolioId =
                GetOrCreatePortfolioId(
                    freelancerId
                );

            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                INSERT INTO PortfolioItems
                (
                    PortfolioId,
                    Title,
                    Description,
                    ProjectUrl,
                    CompletionDate
                )
                VALUES
                (
                    @PortfolioId,
                    @Title,
                    @Description,
                    @ProjectUrl,
                    @CompletionDate
                );

                UPDATE Portfolios

                SET LastUpdated =
                    @Now

                WHERE PortfolioId =
                      @PortfolioId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@PortfolioId",
                portfolioId
            );

            command.Parameters.AddWithValue(
                "@Title",
                title
            );

            command.Parameters.AddWithValue(
                "@Description",
                string.IsNullOrWhiteSpace(
                    description
                )
                    ? DBNull.Value
                    : description
            );

            command.Parameters.AddWithValue(
                "@ProjectUrl",
                string.IsNullOrWhiteSpace(
                    projectUrl
                )
                    ? DBNull.Value
                    : projectUrl
            );

            command.Parameters.AddWithValue(
                "@CompletionDate",
                completionDate
            );

            command.Parameters.AddWithValue(
                "@Now",
                DateTime.Now
            );

            int rowsAffected =
                command.ExecuteNonQuery();

            // INSERT + UPDATE normally means 2 rows affected.
            return rowsAffected > 0;
        }


        // ============================================================
        // GET ONE PORTFOLIO ITEM
        // ============================================================
        public DataRow? GetPortfolioItemById(
            int portfolioItemId,
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PI.PortfolioItemId,
                    PI.PortfolioId,
                    PI.Title,
                    PI.Description,
                    PI.ProjectUrl,
                    PI.CompletionDate

                FROM PortfolioItems PI

                INNER JOIN Portfolios PF
                    ON PI.PortfolioId =
                       PF.PortfolioId

                WHERE
                    PI.PortfolioItemId =
                    @PortfolioItemId

                    AND

                    PF.FreelancerId =
                    @FreelancerId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@PortfolioItemId",
                portfolioItemId
            );

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                return table.Rows[0];
            }

            return null;
        }


        // ============================================================
        // UPDATE PORTFOLIO ITEM
        // ============================================================
        public bool UpdatePortfolioItem(
            int portfolioItemId,
            int freelancerId,
            string title,
            string description,
            string projectUrl,
            DateTime completionDate)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            using SQLiteTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // ----------------------------------------------------
                // 1. UPDATE PORTFOLIO ITEM
                // ----------------------------------------------------
                string updateItemQuery = @"
                    UPDATE PortfolioItems

                    SET
                        Title =
                            @Title,

                        Description =
                            @Description,

                        ProjectUrl =
                            @ProjectUrl,

                        CompletionDate =
                            @CompletionDate

                    WHERE
                        PortfolioItemId =
                        @PortfolioItemId

                        AND

                        PortfolioId IN
                        (
                            SELECT PF.PortfolioId
                            FROM Portfolios PF
                            WHERE PF.FreelancerId =
                                  @FreelancerId
                        );
                ";

                using SQLiteCommand updateItemCommand =
                    new SQLiteCommand(
                        updateItemQuery,
                        connection,
                        transaction
                    );

                updateItemCommand.Parameters.AddWithValue(
                    "@PortfolioItemId",
                    portfolioItemId
                );

                updateItemCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                updateItemCommand.Parameters.AddWithValue(
                    "@Title",
                    title
                );

                updateItemCommand.Parameters.AddWithValue(
                    "@Description",
                    string.IsNullOrWhiteSpace(
                        description
                    )
                        ? DBNull.Value
                        : description
                );

                updateItemCommand.Parameters.AddWithValue(
                    "@ProjectUrl",
                    string.IsNullOrWhiteSpace(
                        projectUrl
                    )
                        ? DBNull.Value
                        : projectUrl
                );

                updateItemCommand.Parameters.AddWithValue(
                    "@CompletionDate",
                    completionDate
                );

                int rowsAffected =
                    updateItemCommand.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    transaction.Rollback();

                    return false;
                }


                // ----------------------------------------------------
                // 2. UPDATE PORTFOLIO LAST UPDATED DATE
                // ----------------------------------------------------
                string updatePortfolioQuery = @"
                    UPDATE Portfolios

                    SET LastUpdated =
                        @Now

                    WHERE FreelancerId =
                          @FreelancerId;
                ";

                using SQLiteCommand updatePortfolioCommand =
                    new SQLiteCommand(
                        updatePortfolioQuery,
                        connection,
                        transaction
                    );

                updatePortfolioCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                updatePortfolioCommand.Parameters.AddWithValue(
                    "@Now",
                    DateTime.Now
                );

                updatePortfolioCommand.ExecuteNonQuery();


                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();

                throw;
            }
        }


        // ============================================================
        // DELETE PORTFOLIO ITEM
        // ============================================================
        public bool DeletePortfolioItem(
            int portfolioItemId,
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            using SQLiteTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // ----------------------------------------------------
                // 1. DELETE PORTFOLIO ITEM
                // ----------------------------------------------------
                string deleteQuery = @"
                    DELETE FROM PortfolioItems

                    WHERE
                        PortfolioItemId =
                        @PortfolioItemId

                        AND

                        PortfolioId IN
                        (
                            SELECT PF.PortfolioId
                            FROM Portfolios PF
                            WHERE PF.FreelancerId =
                                  @FreelancerId
                        );
                ";

                using SQLiteCommand deleteCommand =
                    new SQLiteCommand(
                        deleteQuery,
                        connection,
                        transaction
                    );

                deleteCommand.Parameters.AddWithValue(
                    "@PortfolioItemId",
                    portfolioItemId
                );

                deleteCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                int rowsAffected =
                    deleteCommand.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    transaction.Rollback();

                    return false;
                }


                // ----------------------------------------------------
                // 2. UPDATE PORTFOLIO LAST UPDATED DATE
                // ----------------------------------------------------
                string updatePortfolioQuery = @"
                    UPDATE Portfolios

                    SET LastUpdated =
                        @Now

                    WHERE FreelancerId =
                          @FreelancerId;
                ";

                using SQLiteCommand updatePortfolioCommand =
                    new SQLiteCommand(
                        updatePortfolioQuery,
                        connection,
                        transaction
                    );

                updatePortfolioCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId
                );

                updatePortfolioCommand.Parameters.AddWithValue(
                    "@Now",
                    DateTime.Now
                );

                updatePortfolioCommand.ExecuteNonQuery();


                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();

                throw;
            }
        }


        // ============================================================
        // GET REVIEWS
        // ============================================================
        public DataTable GetReviews(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    R.ReviewId,

                    P.Title AS Project,

                    U.FullName AS Client,

                    R.Rating,
                    R.Comment,
                    R.ReviewDate

                FROM Reviews R

                INNER JOIN ProjectAssignments PA
                    ON R.AssignmentId =
                       PA.AssignmentId

                INNER JOIN Projects P
                    ON PA.ProjectId =
                       P.ProjectId

                INNER JOIN Clients C
                    ON R.ClientId =
                       C.ClientId

                INNER JOIN Users U
                    ON C.UserId =
                       U.UserId

                WHERE
                    R.FreelancerId =
                    @FreelancerId

                ORDER BY
                    R.ReviewDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // ============================================================
        // AVAILABLE PROJECT COUNT
        // ============================================================
        public int GetAvailableProjectsCount()
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)

                FROM Projects

                WHERE Status = 'Open';
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            return Convert.ToInt32(
                command.ExecuteScalar()
            );
        }


        // ============================================================
        // PENDING PROPOSAL COUNT
        // ============================================================
        public int GetPendingProposalsCount(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)

                FROM Proposals

                WHERE
                    FreelancerId =
                    @FreelancerId

                    AND
                    Status = 'Pending';
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            return Convert.ToInt32(
                command.ExecuteScalar()
            );
        }


        // ============================================================
        // ONGOING PROJECT COUNT
        // ============================================================
        public int GetOngoingProjectsCount(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)

                FROM ProjectAssignments

                WHERE
                    FreelancerId =
                    @FreelancerId

                    AND
                    Status = 'Ongoing';
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            return Convert.ToInt32(
                command.ExecuteScalar()
            );
        }


        // ============================================================
        // COMPLETED PROJECT COUNT
        // ============================================================
        public int GetCompletedProjectsCount(
            int freelancerId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)

                FROM ProjectAssignments

                WHERE
                    FreelancerId =
                    @FreelancerId

                    AND
                    Status = 'Completed';
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            return Convert.ToInt32(
                command.ExecuteScalar()
            );
        }
    }
}