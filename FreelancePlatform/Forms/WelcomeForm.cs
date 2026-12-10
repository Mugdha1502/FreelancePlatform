using FreelancePlatform.Data;
using FreelancePlatform.Forms;
using System.Data.SQLite;
using FreelancePlatform.Helpers;

namespace FreelancePlatform
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();

            FormStyleHelper.ApplyStyle(this);


        }

        private void TestDatabaseConnection()
        {
            try
            {
                Database db = new Database();

                using (SQLiteConnection connection = db.GetConnection())
                {
                    connection.Open();

                    MessageBox.Show(
                        "Database connected successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed:\n" + ex.Message
                );
            }
        }


        // KEEP YOUR EXISTING CREATE ACCOUNT CODE
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            Register registerForm = new Register();
            registerForm.Show();
            this.Hide();
        }


        // KEEP YOUR EXISTING LOGIN CODE HERE
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }
    }
}