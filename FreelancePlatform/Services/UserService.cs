using System;
using System.Data;
using FreelancePlatform.Data;
using FreelancePlatform.Models;
using System.Data.SQLite;

namespace FreelancePlatform.Services
{
    public class UserService
    {
        private readonly Database database = new Database();


        // =========================================================
        // CHECK IF USERNAME ALREADY EXISTS
        // =========================================================
        public bool UsernameExists(string username)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM Users
                WHERE UserName = @UserName;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserName",
                username
            );

            int count =
                Convert.ToInt32(command.ExecuteScalar());

            return count > 0;
        }


        // =========================================================
        // REGISTER USER
        // =========================================================
        public int RegisterUser(
            string fullName,
            string username,
            string email,
            string phoneNumber,
            string password,
            string userType)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Users
                (
                    FullName,
                    UserName,
                    Email,
                    PhoneNumber,
                    Password,
                    UserType
                )
                VALUES
                (
                    @FullName,
                    @UserName,
                    @Email,
                    @PhoneNumber,
                    @Password,
                    @UserType
                );

                SELECT last_insert_rowid();
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FullName",
                fullName
            );

            command.Parameters.AddWithValue(
                "@UserName",
                username
            );

            command.Parameters.AddWithValue(
                "@Email",
                email
            );

            command.Parameters.AddWithValue(
                "@PhoneNumber",
                phoneNumber
            );

            command.Parameters.AddWithValue(
                "@Password",
                password
            );

            command.Parameters.AddWithValue(
                "@UserType",
                userType
            );

            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
            {
                throw new Exception(
                    "User account could not be created."
                );
            }

            return Convert.ToInt32(result);
        }


        // =========================================================
        // CREATE FREELANCER PROFILE
        // Returns FreelancerId
        // =========================================================
        public int CreateFreelancer(
            int userId,
            string bio,
            string expertise,
            string interests)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Freelancers
                (
                    UserId,
                    Bio,
                    Expertise,
                    Interests
                )
                VALUES
                (
                    @UserId,
                    @Bio,
                    @Expertise,
                    @Interests
                );

                SELECT last_insert_rowid();
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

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

            object? result = command.ExecuteScalar();

            if (result == null || result == DBNull.Value)
            {
                throw new Exception(
                    "Freelancer profile could not be created."
                );
            }

            return Convert.ToInt32(result);
        }


        // =========================================================
        // CREATE CLIENT PROFILE
        // =========================================================
        public void CreateClient(
            int userId,
            string companyName,
            string address)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Clients
                (
                    UserId,
                    CompanyName,
                    Address
                )
                VALUES
                (
                    @UserId,
                    @CompanyName,
                    @Address
                );
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserId",
                userId
            );

            command.Parameters.AddWithValue(
                "@CompanyName",
                companyName
            );

            command.Parameters.AddWithValue(
                "@Address",
                address
            );

            command.ExecuteNonQuery();
        }


        // =========================================================
        // GET ALL AVAILABLE SKILLS
        // Used by Freelancer Registration
        // =========================================================
        public DataTable GetAllSkills()
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                SELECT
                    SkillId,
                    SkillName
                FROM Skills
                ORDER BY SkillName;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }


        // =========================================================
        // ADD ONE SKILL TO A FREELANCER
        // =========================================================
        public void AddFreelancerSkill(
            int freelancerId,
            int skillId)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO FreelancerSkills
                (
                    FreelancerId,
                    SkillId
                )
                SELECT
                    @FreelancerId,
                    @SkillId
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM FreelancerSkills
                    WHERE FreelancerId = @FreelancerId
                    AND SkillId = @SkillId
                );
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId
            );

            command.Parameters.AddWithValue(
                "@SkillId",
                skillId
            );

            command.ExecuteNonQuery();
        }


        // =========================================================
        // LOGIN USER
        // =========================================================
        public User? LoginUser(
            string username,
            string password)
        {
            using SQLiteConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                SELECT
                    UserId,
                    UserName,
                    FullName,
                    Email,
                    PhoneNumber,
                    UserType
                FROM Users
                WHERE UserName = @UserName
                AND Password = @Password;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@UserName",
                username
            );

            command.Parameters.AddWithValue(
                "@Password",
                password
            );

            using SQLiteDataReader reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                User user = new User
                {
                    UserId =
                        Convert.ToInt32(reader["UserId"]),

                    UserName =
                        reader["UserName"].ToString()!,

                    FullName =
                        reader["FullName"].ToString()!,

                    Email =
                        reader["Email"].ToString()!,

                    PhoneNumber =
                        reader["PhoneNumber"].ToString()!,

                    UserType =
                        reader["UserType"].ToString()!
                };

                return user;
            }

            return null;
        }
    }
}