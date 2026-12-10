using System;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using FreelancePlatform.Helpers;
using FreelancePlatform.Services;

namespace FreelancePlatform.Forms
{
    public partial class Register : Form
    {
        private readonly UserService userService =
            new UserService();


        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public Register()
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            // Run after form is displayed
            this.Shown += Register_Shown;

            // Hide passwords by default
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            // Load skills from database
            LoadSkills();
        }


        // =========================================================
        // FORM SHOWN
        // =========================================================
        private void Register_Shown(
            object? sender,
            EventArgs e)
        {
            // No account type selected initially
            rbFreelancer.Checked = false;
            rbClient.Checked = false;

            // Hide account-specific fields
            pnlFreelancerFields.Visible = false;
            pnlClientFields.Visible = false;

            txtFullName.Focus();
        }


        // =========================================================
        // LOAD SKILLS FROM DATABASE
        // =========================================================
        private void LoadSkills()
        {
            try
            {
                DataTable skills =
                    userService.GetAllSkills();

                clbSkills.DataSource = skills;

                clbSkills.DisplayMember =
                    "SkillName";

                clbSkills.ValueMember =
                    "SkillId";

                clbSkills.CheckOnClick = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load skills:\n" +
                    ex.Message,
                    "Skills Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // CREATE ACCOUNT BUTTON
        // =========================================================
        private void btnRegister_Click(
            object sender,
            EventArgs e)
        {
            // -----------------------------------------------------
            // 1. FULL NAME
            // -----------------------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtFullName.Text))
            {
                MessageBox.Show(
                    "Please enter your full name.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtFullName.Focus();
                return;
            }


            // -----------------------------------------------------
            // 2. USERNAME
            // -----------------------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtUsername.Text))
            {
                MessageBox.Show(
                    "Please enter a username.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsername.Focus();
                return;
            }

            string username =
                txtUsername.Text.Trim();


            // Username length
            if (username.Length < 4 ||
                username.Length > 20)
            {
                MessageBox.Show(
                    "Username must be between 4 and 20 characters.",
                    "Invalid Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsername.Focus();
                txtUsername.SelectAll();

                return;
            }


            // Username cannot contain spaces
            if (username.Contains(" "))
            {
                MessageBox.Show(
                    "Username cannot contain spaces.",
                    "Invalid Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsername.Focus();
                txtUsername.SelectAll();

                return;
            }


            // Allowed username characters
            if (!ValidationHelper.IsValidUsername(
                username))
            {
                MessageBox.Show(
                    "Username can only contain letters, numbers, underscore (_) and @.",
                    "Invalid Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsername.Focus();
                txtUsername.SelectAll();

                return;
            }


            // Username must be unique
            if (userService.UsernameExists(
                username))
            {
                MessageBox.Show(
                    "This username is already taken. Please choose another username.",
                    "Username Already Exists",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUsername.Focus();
                txtUsername.SelectAll();

                return;
            }


            // -----------------------------------------------------
            // 3. EMAIL
            // -----------------------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtEmail.Text))
            {
                MessageBox.Show(
                    "Please enter your email address.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtEmail.Focus();
                return;
            }

            string email =
                txtEmail.Text.Trim();


            if (!IsValidEmail(email))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtEmail.Focus();
                txtEmail.SelectAll();

                return;
            }


            // -----------------------------------------------------
            // 4. PHONE NUMBER
            // -----------------------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtPhoneNumber.Text))
            {
                MessageBox.Show(
                    "Please enter your phone number.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPhoneNumber.Focus();
                return;
            }

            string phoneNumber =
                txtPhoneNumber.Text.Trim();


            // Numbers only
            if (!phoneNumber.All(char.IsDigit))
            {
                MessageBox.Show(
                    "Phone number must contain numbers only.",
                    "Invalid Phone Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPhoneNumber.Focus();
                txtPhoneNumber.SelectAll();

                return;
            }


            // Exactly 10 digits
            if (phoneNumber.Length != 10)
            {
                MessageBox.Show(
                    "Phone number must contain exactly 10 digits.",
                    "Invalid Phone Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPhoneNumber.Focus();
                txtPhoneNumber.SelectAll();

                return;
            }


            // -----------------------------------------------------
            // 5. PASSWORD
            // -----------------------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtPassword.Text))
            {
                MessageBox.Show(
                    "Please enter a password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPassword.Focus();
                return;
            }

            string password =
                txtPassword.Text;


            // 8-12 characters
            if (password.Length < 8 ||
                password.Length > 12)
            {
                MessageBox.Show(
                    "Password must be between 8 and 12 characters long.",
                    "Invalid Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPassword.Focus();
                txtPassword.SelectAll();

                return;
            }


            // Uppercase
            if (!password.Any(char.IsUpper))
            {
                MessageBox.Show(
                    "Password must contain at least one uppercase letter.",
                    "Invalid Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPassword.Focus();
                return;
            }


            // Lowercase
            if (!password.Any(char.IsLower))
            {
                MessageBox.Show(
                    "Password must contain at least one lowercase letter.",
                    "Invalid Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPassword.Focus();
                return;
            }


            // -----------------------------------------------------
            // 6. CONFIRM PASSWORD
            // -----------------------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtConfirmPassword.Text))
            {
                MessageBox.Show(
                    "Please confirm your password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtConfirmPassword.Focus();
                return;
            }


            if (password !=
                txtConfirmPassword.Text)
            {
                MessageBox.Show(
                    "Password and Confirm Password do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtConfirmPassword.Focus();
                txtConfirmPassword.SelectAll();

                return;
            }


            // -----------------------------------------------------
            // 7. ACCOUNT TYPE
            // -----------------------------------------------------
            if (!rbFreelancer.Checked &&
                !rbClient.Checked)
            {
                MessageBox.Show(
                    "Please select an account type.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            // =====================================================
            // 8. FREELANCER VALIDATION
            // =====================================================
            if (rbFreelancer.Checked)
            {
                // Bio
                if (string.IsNullOrWhiteSpace(
                    textBio.Text))
                {
                    MessageBox.Show(
                        "Please enter your bio.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    textBio.Focus();
                    return;
                }


                // Expertise
                if (string.IsNullOrWhiteSpace(
                    txtExpertise.Text))
                {
                    MessageBox.Show(
                        "Please enter your expertise.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtExpertise.Focus();
                    return;
                }


                // Interests
                if (string.IsNullOrWhiteSpace(
                    txtInterests.Text))
                {
                    MessageBox.Show(
                        "Please enter your interests.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtInterests.Focus();
                    return;
                }


                // Skills
                if (clbSkills.CheckedItems.Count == 0)
                {
                    MessageBox.Show(
                        "Please select at least one skill.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    clbSkills.Focus();
                    return;
                }
            }


            // =====================================================
            // 9. CLIENT VALIDATION
            // =====================================================
            if (rbClient.Checked)
            {
                // Company Name
                if (string.IsNullOrWhiteSpace(
                    txtCompanyName.Text))
                {
                    MessageBox.Show(
                        "Please enter the company name.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtCompanyName.Focus();
                    return;
                }


                // Address
                if (string.IsNullOrWhiteSpace(
                    textBox1.Text))
                {
                    MessageBox.Show(
                        "Please enter the address.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    textBox1.Focus();
                    return;
                }
            }


            // -----------------------------------------------------
            // ALL VALIDATION PASSED
            // -----------------------------------------------------
            RegisterUser();
        }


        // =========================================================
        // REGISTER USER IN DATABASE
        // =========================================================
        private void RegisterUser()
        {
            try
            {
                string fullName =
                    txtFullName.Text.Trim();

                string username =
                    txtUsername.Text.Trim();

                string email =
                    txtEmail.Text.Trim();

                string phoneNumber =
                    txtPhoneNumber.Text.Trim();

                string password =
                    txtPassword.Text;


                string userType;

                if (rbFreelancer.Checked)
                {
                    userType = "Freelancer";
                }
                else
                {
                    userType = "Client";
                }


                // -------------------------------------------------
                // INSERT INTO USERS
                // -------------------------------------------------
                int userId =
                    userService.RegisterUser(
                        fullName,
                        username,
                        email,
                        phoneNumber,
                        password,
                        userType
                    );


                // =================================================
                // FREELANCER REGISTRATION
                // =================================================
                if (userType == "Freelancer")
                {
                    string bio =
                        textBio.Text.Trim();

                    string expertise =
                        txtExpertise.Text.Trim();

                    string interests =
                        txtInterests.Text.Trim();


                    // ---------------------------------------------
                    // Create Freelancer and get FreelancerId
                    // ---------------------------------------------
                    int freelancerId =
                        userService.CreateFreelancer(
                            userId,
                            bio,
                            expertise,
                            interests
                        );


                    // ---------------------------------------------
                    // Save selected skills
                    // ---------------------------------------------
                    foreach (
                        DataRowView item
                        in clbSkills.CheckedItems)
                    {
                        int skillId =
                            Convert.ToInt32(
                                item["SkillId"]
                            );

                        userService.AddFreelancerSkill(
                            freelancerId,
                            skillId
                        );
                    }
                }


                // =================================================
                // CLIENT REGISTRATION
                // =================================================
                else if (userType == "Client")
                {
                    string companyName =
                        txtCompanyName.Text.Trim();

                    string address =
                        textBox1.Text.Trim();


                    userService.CreateClient(
                        userId,
                        companyName,
                        address
                    );
                }


                // =================================================
                // SUCCESS
                // =================================================
                MessageBox.Show(
                    "Account created successfully!",
                    "Registration Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );


                // Open Login
                Login loginForm =
                    new Login();

                loginForm.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Registration failed:\n" +
                    ex.Message,
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // EMAIL VALIDATION
        // =========================================================
        private bool IsValidEmail(
            string email)
        {
            try
            {
                MailAddress mailAddress =
                    new MailAddress(email);

                return mailAddress.Address ==
                       email;
            }
            catch
            {
                return false;
            }
        }


        // =========================================================
        // CLIENT RADIO BUTTON
        // =========================================================
        private void rbClient_CheckedChanged(
            object sender,
            EventArgs e)
        {
            if (rbClient.Checked)
            {
                // Show client fields
                pnlClientFields.Visible = true;

                // Hide freelancer fields
                pnlFreelancerFields.Visible = false;
            }
        }


        // =========================================================
        // FREELANCER RADIO BUTTON
        // =========================================================
        private void rbFreelancer_CheckedChanged(
            object sender,
            EventArgs e)
        {
            if (rbFreelancer.Checked)
            {
                // Show freelancer fields
                pnlFreelancerFields.Visible = true;

                // Hide client fields
                pnlClientFields.Visible = false;
            }
        }


        // =========================================================
        // LOGIN BUTTON
        // =========================================================
        private void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            Login loginForm =
                new Login();

            loginForm.Show();

            this.Hide();
        }


        // =========================================================
        // BACK BUTTON
        // =========================================================
        private void btnBack_Click(
            object sender,
            EventArgs e)
        {
            WelcomeForm welcomeForm =
                new WelcomeForm();

            welcomeForm.Show();

            this.Hide();
        }


        // =========================================================
        // SHOW / HIDE PASSWORD
        // =========================================================
        private void btnShowPassword_Click(
            object sender,
            EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !txtPassword.UseSystemPasswordChar;
        }


        // =========================================================
        // SHOW / HIDE CONFIRM PASSWORD
        // =========================================================
        private void button2_Click(
            object sender,
            EventArgs e)
        {
            txtConfirmPassword.UseSystemPasswordChar =
                !txtConfirmPassword.UseSystemPasswordChar;
        }


        // =========================================================
        // EXISTING DESIGNER EVENT
        // =========================================================
        private void label4_Click(
            object sender,
            EventArgs e)
        {
            // Keep because Designer currently references it
        }
    }
}