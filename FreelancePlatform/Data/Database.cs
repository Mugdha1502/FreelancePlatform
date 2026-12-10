using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using System.Text;

namespace FreelancePlatform.Data
{
    public class Database
    {
        // =========================================================
        // SQLITE DATABASE LOCATION
        // ---------------------------------------------------------
        // The database file is stored next to the application:
        //   <application folder>\Database\FreelancePlatform.db
        // The path is built at runtime from the application folder,
        // so no computer-specific path, server name or Windows
        // user name is needed. SQL Server / SSMS are not required.
        // =========================================================
        private const string DatabaseFolderName = "Database";
        private const string DatabaseFileName = "FreelancePlatform.db";

        // Name of the embedded schema + data script (see .csproj)
        private const string SchemaResourceName =
            "FreelancePlatform.Database.FreelancePlatformDB.SQLite.sql";

        // Schema version stored in PRAGMA user_version once the
        // database has been created and filled with initial data.
        private const int SchemaVersion = 1;

        public static string DatabaseFolder =>
            Path.Combine(AppContext.BaseDirectory, DatabaseFolderName);

        public static string DatabasePath =>
            Path.Combine(DatabaseFolder, DatabaseFileName);

        // Foreign Keys=True turns on foreign key enforcement for
        // every connection created by GetConnection().
        private readonly string connectionString =
            BuildConnectionString();

        private static string BuildConnectionString()
        {
            SQLiteConnectionStringBuilder builder =
                new SQLiteConnectionStringBuilder
                {
                    DataSource = DatabasePath,
                    ForeignKeys = true
                };

            return builder.ToString();
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }


        // =========================================================
        // INITIALIZE DATABASE
        // ---------------------------------------------------------
        // Called once from Program.Main() before the first form.
        // 1. Creates the Database folder if it does not exist.
        // 2. Opens (and, if missing, creates) FreelancePlatform.db.
        // 3. If the database has not been initialized yet
        //    (PRAGMA user_version = 0), runs the embedded script
        //    that creates all tables, constraints and the existing
        //    data, inside one transaction.
        // 4. If the database already exists and is initialized,
        //    nothing is changed and no data is duplicated.
        // =========================================================
        public static void Initialize()
        {
            Directory.CreateDirectory(DatabaseFolder);

            Database database = new Database();

            using SQLiteConnection connection =
                database.GetConnection();

            connection.Open();

            long currentVersion;

            using (SQLiteCommand versionCommand =
                new SQLiteCommand("PRAGMA user_version;", connection))
            {
                currentVersion =
                    Convert.ToInt64(versionCommand.ExecuteScalar());
            }

            if (currentVersion >= SchemaVersion)
            {
                // Database already created - keep existing data.
                return;
            }

            string script = ReadSchemaScript();

            using SQLiteTransaction transaction =
                connection.BeginTransaction();

            try
            {
                using (SQLiteCommand scriptCommand =
                    new SQLiteCommand(script, connection, transaction))
                {
                    scriptCommand.ExecuteNonQuery();
                }

                using (SQLiteCommand setVersionCommand =
                    new SQLiteCommand(
                        "PRAGMA user_version = " + SchemaVersion + ";",
                        connection,
                        transaction))
                {
                    setVersionCommand.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }


        // =========================================================
        // READ EMBEDDED SCHEMA SCRIPT
        // =========================================================
        private static string ReadSchemaScript()
        {
            Assembly assembly = typeof(Database).Assembly;

            using Stream? stream =
                assembly.GetManifestResourceStream(SchemaResourceName);

            if (stream == null)
            {
                throw new InvalidOperationException(
                    "The database script '" + SchemaResourceName +
                    "' was not found in the application.");
            }

            using StreamReader reader =
                new StreamReader(stream, Encoding.UTF8);

            return reader.ReadToEnd();
        }
    }
}
