using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class Login : Form
    {
        // =====================================================
        // SERVICE
        // =====================================================
        private readonly UserService userService =
            new UserService();

        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public Login()
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            // Hide password when Login form opens
            textBox1.UseSystemPasswordChar = true;
        }

        // =====================================================
        // LOGIN BUTTON
        // =====================================================
        private void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            // =================================================
            // 1. USERNAME VALIDATION
            // =================================================
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show(
                    "Please enter your username.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsername.Focus();
                return;
            }

            // =================================================
            // 2. PASSWORD VALIDATION
            // =================================================
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox1.Focus();
                return;
            }

            // Get entered values
            string username =
                txtUsername.Text.Trim();

            string password =
                textBox1.Text;

            try
            {
                // =================================================
                // 3. CHECK LOGIN DETAILS IN DATABASE
                // =================================================
                var user =
                    userService.LoginUser(
                        username,
                        password
                    );

                // =================================================
                // 4. INVALID LOGIN
                // =================================================
                if (user == null)
                {
                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    textBox1.Clear();
                    textBox1.Focus();

                    return;
                }

                // =================================================
                // 5. GET LOGGED-IN USER INFORMATION
                // =================================================
                int userId =
                    user.UserId;

                string fullName =
                    user.FullName ?? "";

                string userType =
                    user.UserType?.Trim() ?? "";

                // =================================================
                // 6. LOGIN SUCCESSFUL
                // =================================================
                MessageBox.Show(
                    "Login successful! Welcome " +
                    fullName + ".",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // =================================================
                // 7. OPEN CLIENT DASHBOARD
                // =================================================
                if (userType.Equals(
                    "Client",
                    StringComparison.OrdinalIgnoreCase))
                {
                    ClientDashboard dashboard =
                        new ClientDashboard(
                            userId,
                            fullName
                        );

                    dashboard.Show();

                    this.Hide();
                }

                // =================================================
                // 8. OPEN FREELANCER DASHBOARD
                // =================================================
                else if (userType.Equals(
                    "Freelancer",
                    StringComparison.OrdinalIgnoreCase))
                {
                    FreelancerDashboard dashboard =
                        new FreelancerDashboard(
                            userId,
                            fullName
                        );

                    dashboard.Show();

                    this.Hide();
                }

                // =================================================
                // 9. UNKNOWN USER TYPE
                // =================================================
                else
                {
                    MessageBox.Show(
                        "Unknown account type: " +
                        userType,
                        "Login Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login failed:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // SHOW / HIDE PASSWORD
        // =====================================================
        private void btnShowPassword_Click(
            object sender,
            EventArgs e)
        {
            textBox1.UseSystemPasswordChar =
                !textBox1.UseSystemPasswordChar;
        }

        // =====================================================
        // CREATE ACCOUNT
        // =====================================================
        private void btnCreateAccount_Click(
            object sender,
            EventArgs e)
        {
            Register registerForm =
                new Register();

            registerForm.Show();

            this.Hide();
        }

        // =====================================================
        // REGISTER
        // =====================================================
        private void btnRegister_Click(
            object sender,
            EventArgs e)
        {
            Register registerForm =
                new Register();

            registerForm.Show();

            this.Hide();
        }

        // =====================================================
        // BACK
        // =====================================================
        private void btnBack_Click(
            object sender,
            EventArgs e)
        {
            WelcomeForm welcomeForm =
                new WelcomeForm();

            welcomeForm.Show();

            this.Hide();
        }
    }
}