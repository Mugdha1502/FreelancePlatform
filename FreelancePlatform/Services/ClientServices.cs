using System;
using System.Collections.Generic;
using System.Data;
using FreelancePlatform.Data;
using System.Data.SQLite;

namespace FreelancePlatform.Services
{
    public class ClientService
    {
        private readonly Database database = new Database();


        // =====================================================
        // GET CLIENT ID USING LOGGED-IN USER ID
        // =====================================================
        public int GetClientId(int userId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT ClientId
                FROM Clients
                WHERE UserId = @UserId";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId",
                userId);

            object? result =
                command.ExecuteScalar();

            if (result != null &&
                result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            return 0;
        }


        // =====================================================
        // GET TOTAL PROJECTS
        // =====================================================
        public int GetTotalProjects(int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM Projects
                WHERE ClientId = @ClientId";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            return Convert.ToInt32(
                command.ExecuteScalar());
        }


        // =====================================================
        // GET TOTAL ONGOING PROJECTS
        // =====================================================
        public int GetOngoingProjects(int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM Projects
                WHERE ClientId = @ClientId
                AND Status = 'Ongoing'";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            return Convert.ToInt32(
                command.ExecuteScalar());
        }


        // =====================================================
        // GET TOTAL COMPLETED PROJECTS
        // =====================================================
        public int GetCompletedProjects(int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM Projects
                WHERE ClientId = @ClientId
                AND Status = 'Completed'";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            return Convert.ToInt32(
                command.ExecuteScalar());
        }


        // =====================================================
        // GET RECENT PROJECTS FOR CLIENT DASHBOARD
        // =====================================================
        public DataTable GetRecentProjects(int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    Title,
                    Budget,
                    Deadline,
                    Status
                FROM Projects
                WHERE ClientId = @ClientId
                ORDER BY DatePosted DESC
                LIMIT 5";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET ALL SKILLS
        // =====================================================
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
                new SQLiteCommand(
                    query,
                    connection);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // CREATE PROJECT WITH REQUIRED SKILLS
        // =====================================================
        public int CreateProjectWithSkills(
            int clientId,
            string title,
            string description,
            decimal budget,
            DateTime deadline,
            List<int> skillIds)
        {
            if (skillIds == null ||
                skillIds.Count == 0)
            {
                throw new ArgumentException(
                    "At least one required skill must be selected.",
                    nameof(skillIds));
            }


            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();


            using SQLiteTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // =============================================
                // 1. CREATE PROJECT
                // =============================================
                string projectQuery = @"
                    INSERT INTO Projects
                    (
                        ClientId,
                        Title,
                        Description,
                        Budget,
                        Deadline,
                        DatePosted,
                        Status
                    )
                    VALUES
                    (
                        @ClientId,
                        @Title,
                        @Description,
                        @Budget,
                        @Deadline,
                        @DatePosted,
                        @Status
                    );

                    SELECT last_insert_rowid();
                ";


                using SQLiteCommand projectCommand =
                    new SQLiteCommand(
                        projectQuery,
                        connection,
                        transaction);


                projectCommand.Parameters.AddWithValue(
                    "@ClientId",
                    clientId);

                projectCommand.Parameters.AddWithValue(
                    "@Title",
                    title);

                projectCommand.Parameters.AddWithValue(
                    "@Description",
                    description);

                projectCommand.Parameters.AddWithValue(
                    "@Budget",
                    budget);

                projectCommand.Parameters.AddWithValue(
                    "@Deadline",
                    deadline);

                projectCommand.Parameters.AddWithValue(
                    "@DatePosted",
                    DateTime.Now);

                projectCommand.Parameters.AddWithValue(
                    "@Status",
                    "Open");


                object? result =
                    projectCommand.ExecuteScalar();


                if (result == null ||
                    result == DBNull.Value)
                {
                    transaction.Rollback();

                    throw new InvalidOperationException(
                        "The project could not be created.");
                }


                int projectId =
                    Convert.ToInt32(result);


                // =============================================
                // 2. SAVE REQUIRED PROJECT SKILLS
                // =============================================
                string skillQuery = @"
                    INSERT INTO ProjectSkills
                    (
                        ProjectId,
                        SkillId
                    )
                    VALUES
                    (
                        @ProjectId,
                        @SkillId
                    );
                ";


                foreach (int skillId in skillIds)
                {
                    using SQLiteCommand skillCommand =
                        new SQLiteCommand(
                            skillQuery,
                            connection,
                            transaction);


                    skillCommand.Parameters.AddWithValue(
                        "@ProjectId",
                        projectId);

                    skillCommand.Parameters.AddWithValue(
                        "@SkillId",
                        skillId);


                    skillCommand.ExecuteNonQuery();
                }


                // =============================================
                // 3. COMMIT PROJECT AND SKILLS
                // =============================================
                transaction.Commit();

                return projectId;
            }
            catch
            {
                transaction.Rollback();

                throw;
            }
        }


        // =====================================================
        // CREATE / POST NEW PROJECT
        // EXISTING METHOD - KEPT FOR COMPATIBILITY
        // =====================================================
        public int CreateProject(
            int clientId,
            string title,
            string description,
            decimal budget,
            DateTime deadline)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                INSERT INTO Projects
                (
                    ClientId,
                    Title,
                    Description,
                    Budget,
                    Deadline,
                    DatePosted,
                    Status
                )
                VALUES
                (
                    @ClientId,
                    @Title,
                    @Description,
                    @Budget,
                    @Deadline,
                    @DatePosted,
                    @Status
                );

                SELECT last_insert_rowid();
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            command.Parameters.AddWithValue(
                "@Title",
                title);

            command.Parameters.AddWithValue(
                "@Description",
                description);

            command.Parameters.AddWithValue(
                "@Budget",
                budget);

            command.Parameters.AddWithValue(
                "@Deadline",
                deadline);

            command.Parameters.AddWithValue(
                "@DatePosted",
                DateTime.Now);

            command.Parameters.AddWithValue(
                "@Status",
                "Open");

            object? result =
                command.ExecuteScalar();

            if (result != null &&
                result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            return 0;
        }


        // =====================================================
        // GET ALL PROJECTS FOR MY PROJECTS FORM
        // =====================================================
        public DataTable GetClientProjects(int clientId)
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
                    Status
                FROM Projects
                WHERE ClientId = @ClientId
                ORDER BY DatePosted DESC";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET PROJECTS BY STATUS
        // =====================================================
        public DataTable GetClientProjectsByStatus(
            int clientId,
            string status)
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
                    Status
                FROM Projects
                WHERE ClientId = @ClientId
                AND Status = @Status
                ORDER BY DatePosted DESC";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            command.Parameters.AddWithValue(
                "@Status",
                status);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET ONE PROJECT BY PROJECT ID
        // =====================================================
        public DataRow? GetProjectById(
            int projectId,
            int clientId)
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
                WHERE ProjectId = @ProjectId
                AND ClientId = @ClientId";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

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


        // =====================================================
        // UPDATE PROJECT
        // =====================================================
        public bool UpdateProject(
            int projectId,
            int clientId,
            string title,
            string description,
            decimal budget,
            DateTime deadline,
            string status)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                UPDATE Projects
                SET
                    Title = @Title,
                    Description = @Description,
                    Budget = @Budget,
                    Deadline = @Deadline,
                    Status = @Status
                WHERE ProjectId = @ProjectId
                AND ClientId = @ClientId";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Title",
                title);

            command.Parameters.AddWithValue(
                "@Description",
                description);

            command.Parameters.AddWithValue(
                "@Budget",
                budget);

            command.Parameters.AddWithValue(
                "@Deadline",
                deadline);

            command.Parameters.AddWithValue(
                "@Status",
                status);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            int rowsAffected =
                command.ExecuteNonQuery();

            return rowsAffected > 0;
        }


        // =====================================================
        // DELETE PROJECT
        // =====================================================
        public bool DeleteProject(
            int projectId,
            int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                DELETE FROM Projects
                WHERE ProjectId = @ProjectId
                AND ClientId = @ClientId";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            int rowsAffected =
                command.ExecuteNonQuery();

            return rowsAffected > 0;
        }


        // =====================================================
        // GET PROJECTS FOR RECEIVED PROPOSALS FILTER
        // =====================================================
        public DataTable GetClientProjectsForFilter(
            int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    ProjectId,
                    Title
                FROM Projects
                WHERE ClientId = @ClientId
                ORDER BY DatePosted DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET ALL PROPOSALS RECEIVED BY CLIENT
        // =====================================================
        public DataTable GetClientProposals(
            int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PR.ProposalId,
                    PR.ProjectId,
                    PR.FreelancerId,
                    P.Title AS Project,
                    U.FullName AS Freelancer,
                    PR.ProposedAmount,
                    PR.EstimatedCompletionDate,
                    PR.Status
                FROM Proposals PR

                INNER JOIN Projects P
                    ON PR.ProjectId = P.ProjectId

                INNER JOIN Freelancers F
                    ON PR.FreelancerId = F.FreelancerId

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                WHERE P.ClientId = @ClientId

                ORDER BY PR.SubmissionDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET PROPOSALS FOR SELECTED PROJECT
        // =====================================================
        public DataTable GetProposalsByProject(
            int clientId,
            int projectId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PR.ProposalId,
                    PR.ProjectId,
                    PR.FreelancerId,
                    P.Title AS Project,
                    U.FullName AS Freelancer,
                    PR.ProposedAmount,
                    PR.EstimatedCompletionDate,
                    PR.Status
                FROM Proposals PR

                INNER JOIN Projects P
                    ON PR.ProjectId = P.ProjectId

                INNER JOIN Freelancers F
                    ON PR.FreelancerId = F.FreelancerId

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                WHERE
                    P.ClientId = @ClientId
                    AND P.ProjectId = @ProjectId

                ORDER BY PR.SubmissionDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET RECEIVED PROPOSALS FOR ONE PROJECT
        // =====================================================
        public DataTable GetReceivedProposals(
            int clientId,
            int projectId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    PR.ProposalId,
                    PR.ProjectId,
                    PR.FreelancerId,
                    P.Title AS ProjectTitle,
                    U.FullName AS Freelancer,
                    PR.ProposedAmount,
                    PR.ProposalMessage,
                    PR.EstimatedCompletionDate,
                    PR.SubmissionDate,
                    PR.Status
                FROM Proposals PR

                INNER JOIN Projects P
                    ON PR.ProjectId = P.ProjectId

                INNER JOIN Freelancers F
                    ON PR.FreelancerId = F.FreelancerId

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                WHERE
                    P.ClientId = @ClientId
                    AND P.ProjectId = @ProjectId

                ORDER BY PR.SubmissionDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            command.Parameters.AddWithValue(
                "@ProjectId",
                projectId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table =
                new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET ONE PROPOSAL DETAILS
        // CLIENT SIDE
        // =====================================================
        public DataRow? GetProposalDetails(
            int proposalId,
            int clientId)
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
                    ON PR.ProjectId = P.ProjectId

                WHERE
                    PR.ProposalId = @ProposalId
                    AND P.ClientId = @ClientId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ProposalId",
                proposalId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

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


        // =====================================================
        // ACCEPT PROPOSAL
        // =====================================================
        public bool AcceptProposal(
            int proposalId,
            int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            using SQLiteTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // =============================================
                // 1. GET SELECTED PROPOSAL
                // =============================================
                string proposalQuery = @"
                    SELECT
                        PR.ProjectId,
                        PR.FreelancerId,
                        PR.ProposedAmount,
                        PR.EstimatedCompletionDate,
                        PR.Status

                    FROM Proposals PR

                    INNER JOIN Projects P
                        ON PR.ProjectId = P.ProjectId

                    WHERE
                        PR.ProposalId = @ProposalId
                        AND P.ClientId = @ClientId;
                ";


                using SQLiteCommand proposalCommand =
                    new SQLiteCommand(
                        proposalQuery,
                        connection,
                        transaction);


                proposalCommand.Parameters.AddWithValue(
                    "@ProposalId",
                    proposalId);

                proposalCommand.Parameters.AddWithValue(
                    "@ClientId",
                    clientId);


                int projectId;
                int freelancerId;
                decimal agreedAmount;
                DateTime agreedDeadline;
                string proposalStatus;


                using (SQLiteDataReader reader =
                    proposalCommand.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        transaction.Rollback();

                        return false;
                    }


                    projectId =
                        Convert.ToInt32(
                            reader["ProjectId"]);


                    freelancerId =
                        Convert.ToInt32(
                            reader["FreelancerId"]);


                    agreedAmount =
                        Convert.ToDecimal(
                            reader["ProposedAmount"]);


                    agreedDeadline =
                        Convert.ToDateTime(
                            reader[
                                "EstimatedCompletionDate"
                            ]);


                    proposalStatus =
                        reader["Status"]?.ToString()
                        ?? "";
                }


                // =============================================
                // 2. ONLY PENDING PROPOSALS CAN BE ACCEPTED
                // =============================================
                if (!proposalStatus.Equals(
                    "Pending",
                    StringComparison.OrdinalIgnoreCase))
                {
                    transaction.Rollback();

                    return false;
                }


                // =============================================
                // 3. CHECK IF ASSIGNMENT ALREADY EXISTS
                // =============================================
                string assignmentCheckQuery = @"
                    SELECT COUNT(*)
                    FROM ProjectAssignments
                    WHERE ProjectId = @ProjectId;
                ";


                using SQLiteCommand assignmentCheckCommand =
                    new SQLiteCommand(
                        assignmentCheckQuery,
                        connection,
                        transaction);


                assignmentCheckCommand.Parameters.AddWithValue(
                    "@ProjectId",
                    projectId);


                int assignmentCount =
                    Convert.ToInt32(
                        assignmentCheckCommand
                            .ExecuteScalar());


                if (assignmentCount > 0)
                {
                    transaction.Rollback();

                    return false;
                }


                // =============================================
                // 4. ACCEPT SELECTED PROPOSAL
                // =============================================
                string acceptQuery = @"
                    UPDATE Proposals
                    SET Status = 'Accepted'
                    WHERE ProposalId = @ProposalId
                    AND Status = 'Pending';
                ";


                using SQLiteCommand acceptCommand =
                    new SQLiteCommand(
                        acceptQuery,
                        connection,
                        transaction);


                acceptCommand.Parameters.AddWithValue(
                    "@ProposalId",
                    proposalId);


                int acceptedRows =
                    acceptCommand.ExecuteNonQuery();


                if (acceptedRows == 0)
                {
                    transaction.Rollback();

                    return false;
                }


                // =============================================
                // 5. REJECT OTHER PENDING PROPOSALS
                // =============================================
                string rejectOthersQuery = @"
                    UPDATE Proposals
                    SET Status = 'Rejected'
                    WHERE ProjectId = @ProjectId
                    AND ProposalId <> @ProposalId
                    AND Status = 'Pending';
                ";


                using SQLiteCommand rejectOthersCommand =
                    new SQLiteCommand(
                        rejectOthersQuery,
                        connection,
                        transaction);


                rejectOthersCommand.Parameters.AddWithValue(
                    "@ProjectId",
                    projectId);

                rejectOthersCommand.Parameters.AddWithValue(
                    "@ProposalId",
                    proposalId);


                rejectOthersCommand.ExecuteNonQuery();


                // =============================================
                // 6. CHANGE PROJECT TO ONGOING
                // =============================================
                string projectQuery = @"
                    UPDATE Projects
                    SET Status = 'Ongoing'
                    WHERE ProjectId = @ProjectId
                    AND ClientId = @ClientId;
                ";


                using SQLiteCommand projectCommand =
                    new SQLiteCommand(
                        projectQuery,
                        connection,
                        transaction);


                projectCommand.Parameters.AddWithValue(
                    "@ProjectId",
                    projectId);

                projectCommand.Parameters.AddWithValue(
                    "@ClientId",
                    clientId);


                projectCommand.ExecuteNonQuery();


                // =============================================
                // 7. CREATE PROJECT ASSIGNMENT
                // =============================================
                string assignmentQuery = @"
                    INSERT INTO ProjectAssignments
                    (
                        ProposalId,
                        ProjectId,
                        FreelancerId,
                        AssignedDate,
                        StartDate,
                        AgreedAmount,
                        AgreedDeadline,
                        CompletionDate,
                        ProgressPercentage,
                        Status
                    )
                    VALUES
                    (
                        @ProposalId,
                        @ProjectId,
                        @FreelancerId,
                        @AssignedDate,
                        @StartDate,
                        @AgreedAmount,
                        @AgreedDeadline,
                        NULL,
                        0,
                        'Ongoing'
                    );
                ";


                using SQLiteCommand assignmentCommand =
                    new SQLiteCommand(
                        assignmentQuery,
                        connection,
                        transaction);


                assignmentCommand.Parameters.AddWithValue(
                    "@ProposalId",
                    proposalId);

                assignmentCommand.Parameters.AddWithValue(
                    "@ProjectId",
                    projectId);

                assignmentCommand.Parameters.AddWithValue(
                    "@FreelancerId",
                    freelancerId);

                assignmentCommand.Parameters.AddWithValue(
                    "@AssignedDate",
                    DateTime.Now);

                assignmentCommand.Parameters.AddWithValue(
                    "@StartDate",
                    DateTime.Now);

                assignmentCommand.Parameters.AddWithValue(
                    "@AgreedAmount",
                    agreedAmount);

                assignmentCommand.Parameters.AddWithValue(
                    "@AgreedDeadline",
                    agreedDeadline);


                assignmentCommand.ExecuteNonQuery();


                // =============================================
                // 8. COMMIT
                // =============================================
                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();

                throw;
            }
        }


        // =====================================================
        // REJECT PROPOSAL
        // =====================================================
        public bool RejectProposal(
            int proposalId,
            int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
                UPDATE Proposals
                SET Status = 'Rejected'

                WHERE
                    ProposalId = @ProposalId
                    AND Status = 'Pending'
                    AND ProjectId IN
                    (
                        SELECT P.ProjectId
                        FROM Projects P
                        WHERE P.ClientId = @ClientId
                    );
            ";


            using SQLiteCommand command =
                new SQLiteCommand(
                    query,
                    connection);


            command.Parameters.AddWithValue(
                "@ProposalId",
                proposalId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);


            int rowsAffected =
                command.ExecuteNonQuery();


            return rowsAffected > 0;
        }
        // =====================================================
        // GET CLIENT ONGOING PROJECTS
        // =====================================================

        public DataTable GetClientOngoingProjects(int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
                SELECT
                    PA.AssignmentId,
                    P.ProjectId,
                    P.Title,
                    U.FullName AS Freelancer,
                    PA.AgreedAmount,
                    PA.AssignedDate,
                    PA.StartDate,
                    PA.AgreedDeadline,
                    PA.ProgressPercentage AS Progress,
                    PA.Status

                FROM ProjectAssignments PA

                INNER JOIN Projects P
                    ON PA.ProjectId = P.ProjectId

                INNER JOIN Freelancers F
                    ON PA.FreelancerId = F.FreelancerId

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                WHERE
                    P.ClientId = @ClientId
                    AND PA.Status = 'Ongoing'

                ORDER BY
                    PA.AssignedDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(
                    command
                );

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET ONE CLIENT ONGOING PROJECT DETAILS
        // =====================================================

        public DataRow? GetClientOngoingProjectDetails(
            int assignmentId,
            int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
                SELECT
                    PA.AssignmentId,
                    P.ProjectId,
                    P.Title AS ProjectTitle,
                    P.Description,

                    U.FullName AS Freelancer,
                    U.Email AS FreelancerEmail,

                    PA.AgreedAmount,
                    PA.AssignedDate,
                    PA.StartDate,
                    PA.AgreedDeadline,
                    PA.ProgressPercentage,
                    PA.Status

                FROM ProjectAssignments PA

                INNER JOIN Projects P
                    ON PA.ProjectId = P.ProjectId

                INNER JOIN Freelancers F
                    ON PA.FreelancerId = F.FreelancerId

                INNER JOIN Users U
                    ON F.UserId = U.UserId

                WHERE
                    PA.AssignmentId = @AssignmentId
                    AND P.ClientId = @ClientId;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(
                    query,
                    connection
                );

            command.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId
            );

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId
            );

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(
                    command
                );

            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return table.Rows[0];
        }

        // =====================================================
        // GET CLIENT COMPLETED PROJECTS
        // =====================================================

        public DataTable GetClientCompletedProjects(int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
        SELECT
            PA.AssignmentId,
            P.ProjectId,
            P.Title,
            U.FullName AS Freelancer,
            PA.AgreedAmount,
            PA.StartDate,
            PA.CompletionDate,
            PA.Status

        FROM ProjectAssignments PA

        INNER JOIN Projects P
            ON PA.ProjectId = P.ProjectId

        INNER JOIN Freelancers F
            ON PA.FreelancerId = F.FreelancerId

        INNER JOIN Users U
            ON F.UserId = U.UserId

        WHERE
            P.ClientId = @ClientId
            AND PA.Status = 'Completed'

        ORDER BY
            PA.CompletionDate DESC;
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET CLIENT COMPLETED PROJECT DETAILS
        // =====================================================

        public DataRow? GetClientCompletedProjectDetails(
            int assignmentId,
            int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
        SELECT
            PA.AssignmentId,
            P.ProjectId,
            P.Title AS ProjectTitle,
            P.Description,
            U.FullName AS Freelancer,
            PA.AgreedAmount,
            PA.AssignedDate,
            PA.StartDate,
            PA.AgreedDeadline,
            PA.CompletionDate,
            PA.Status

        FROM ProjectAssignments PA

        INNER JOIN Projects P
            ON PA.ProjectId = P.ProjectId

        INNER JOIN Freelancers F
            ON PA.FreelancerId = F.FreelancerId

        INNER JOIN Users U
            ON F.UserId = U.UserId

        WHERE
            PA.AssignmentId = @AssignmentId
            AND P.ClientId = @ClientId
            AND PA.Status = 'Completed';
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return table.Rows[0];
        }


        // =====================================================
        // GET CLIENT REVIEW PROJECTS
        // =====================================================

        public DataTable GetClientReviewProjects(int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
        SELECT
            PA.AssignmentId,
            PA.FreelancerId,
            P.Title AS Project,
            U.FullName AS Freelancer,
            PA.CompletionDate,
            R.Rating

        FROM ProjectAssignments PA

        INNER JOIN Projects P
            ON PA.ProjectId = P.ProjectId

        INNER JOIN Freelancers F
            ON PA.FreelancerId = F.FreelancerId

        INNER JOIN Users U
            ON F.UserId = U.UserId

        LEFT JOIN Reviews R
            ON PA.AssignmentId = R.AssignmentId
            AND R.ClientId = @ClientId

        WHERE
            P.ClientId = @ClientId
            AND PA.Status = 'Completed'

        ORDER BY
            PA.CompletionDate DESC;
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET REVIEW PROJECT DETAILS
        // =====================================================

        public DataRow? GetClientReviewProjectDetails(
            int assignmentId,
            int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
        SELECT
            PA.AssignmentId,
            PA.FreelancerId,
            P.Title AS Project,
            U.FullName AS Freelancer

        FROM ProjectAssignments PA

        INNER JOIN Projects P
            ON PA.ProjectId = P.ProjectId

        INNER JOIN Freelancers F
            ON PA.FreelancerId = F.FreelancerId

        INNER JOIN Users U
            ON F.UserId = U.UserId

        WHERE
            PA.AssignmentId = @AssignmentId
            AND P.ClientId = @ClientId
            AND PA.Status = 'Completed';
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return table.Rows[0];
        }


        // =====================================================
        // CHECK WHETHER CLIENT REVIEW EXISTS
        // =====================================================

        public bool ClientReviewExists(
            int assignmentId,
            int clientId)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
        SELECT COUNT(*)
        FROM Reviews
        WHERE AssignmentId = @AssignmentId
        AND ClientId = @ClientId;
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            int count =
                Convert.ToInt32(
                    command.ExecuteScalar());

            return count > 0;
        }


        // =====================================================
        // ADD CLIENT REVIEW
        // =====================================================

        public bool AddClientReview(
            int assignmentId,
            int clientId,
            int freelancerId,
            int rating,
            string comment)
        {
            if (rating < 1 || rating > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(rating),
                    "Rating must be between 1 and 5.");
            }

            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            // Verify that this assignment really belongs
            // to the logged-in client and is completed.
            string verifyQuery = @"
        SELECT COUNT(*)

        FROM ProjectAssignments PA

        INNER JOIN Projects P
            ON PA.ProjectId = P.ProjectId

        WHERE
            PA.AssignmentId = @AssignmentId
            AND PA.FreelancerId = @FreelancerId
            AND P.ClientId = @ClientId
            AND PA.Status = 'Completed';
    ";

            using SQLiteCommand verifyCommand =
                new SQLiteCommand(
                    verifyQuery,
                    connection);

            verifyCommand.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            verifyCommand.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId);

            verifyCommand.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            int validAssignment =
                Convert.ToInt32(
                    verifyCommand.ExecuteScalar());

            if (validAssignment == 0)
            {
                return false;
            }

            // Prevent duplicate review.
            string duplicateQuery = @"
        SELECT COUNT(*)
        FROM Reviews
        WHERE AssignmentId = @AssignmentId
        AND ClientId = @ClientId;
    ";

            using SQLiteCommand duplicateCommand =
                new SQLiteCommand(
                    duplicateQuery,
                    connection);

            duplicateCommand.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            duplicateCommand.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            int existingReviews =
                Convert.ToInt32(
                    duplicateCommand.ExecuteScalar());

            if (existingReviews > 0)
            {
                return false;
            }

            string insertQuery = @"
        INSERT INTO Reviews
        (
            AssignmentId,
            ClientId,
            FreelancerId,
            Rating,
            Comment,
            ReviewDate
        )
        VALUES
        (
            @AssignmentId,
            @ClientId,
            @FreelancerId,
            @Rating,
            @Comment,
            @ReviewDate
        );
    ";

            using SQLiteCommand insertCommand =
                new SQLiteCommand(
                    insertQuery,
                    connection);

            insertCommand.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            insertCommand.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            insertCommand.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId);

            insertCommand.Parameters.AddWithValue(
                "@Rating",
                rating);

            insertCommand.Parameters.AddWithValue(
                "@Comment",
                comment);

            insertCommand.Parameters.AddWithValue(
                "@ReviewDate",
                DateTime.Now);

            int rowsAffected =
                insertCommand.ExecuteNonQuery();

            return rowsAffected > 0;
        }


        // =====================================================
        // GET CLIENT REVIEW DETAILS
        // =====================================================

        public DataRow? GetClientReviewDetails(
            int assignmentId,
            int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
        SELECT
            R.ReviewId,
            R.AssignmentId,
            P.Title AS Project,
            U.FullName AS Freelancer,
            R.Rating,
            R.Comment,
            R.ReviewDate

        FROM Reviews R

        INNER JOIN ProjectAssignments PA
            ON R.AssignmentId = PA.AssignmentId

        INNER JOIN Projects P
            ON PA.ProjectId = P.ProjectId

        INNER JOIN Freelancers F
            ON R.FreelancerId = F.FreelancerId

        INNER JOIN Users U
            ON F.UserId = U.UserId

        WHERE
            R.AssignmentId = @AssignmentId
            AND R.ClientId = @ClientId
            AND P.ClientId = @ClientId;
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return table.Rows[0];
        }


        // =====================================================
        // GET CLIENT PROFILE
        // =====================================================

        public DataRow? GetClientProfile(int clientId)
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
        SELECT
            C.ClientId,
            C.UserId,
            U.FullName,
            U.Email,
            U.PhoneNumber,
            C.CompanyName,
            C.Address

        FROM Clients C

        INNER JOIN Users U
            ON C.UserId = U.UserId

        WHERE C.ClientId = @ClientId;
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return table.Rows[0];
        }


        // =====================================================
        // UPDATE CLIENT PROFILE
        // =====================================================

        public bool UpdateClientProfile(
            int clientId,
            string companyName,
            string address)
        {
            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            string query = @"
        UPDATE Clients
        SET
            CompanyName = @CompanyName,
            Address = @Address
        WHERE ClientId = @ClientId;
    ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@CompanyName",
                companyName);

            command.Parameters.AddWithValue(
                "@Address",
                address);

            command.Parameters.AddWithValue(
                "@ClientId",
                clientId);

            int rowsAffected =
                command.ExecuteNonQuery();

            return rowsAffected > 0;
        }
    }
}
  
