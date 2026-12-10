namespace FreelancePlatform
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Create / open the local SQLite database
            // (Database\FreelancePlatform.db) before the first form opens.
            try
            {
                FreelancePlatform.Data.Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The local database could not be initialized:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            Application.Run(new WelcomeForm());
        }
    }
}