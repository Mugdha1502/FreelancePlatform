namespace FreelancePlatform.Forms
{
    partial class Register
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            lblTitle = new Label();
            panel1 = new Panel();
            button2 = new Button();
            btnShowPassword = new Button();
            pnlFreelancerFields = new Panel();
            label5 = new Label();
            txtInterests = new TextBox();
            txtExpertise = new TextBox();
            textBio = new TextBox();
            label4 = new Label();
            label3 = new Label();
            pnlClientFields = new Panel();
            textBox1 = new TextBox();
            txtCompanyName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnBack = new Button();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            txtPhoneNumber = new TextBox();
            txtEmail = new TextBox();
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            btnLogin = new Button();
            lblAlreadyAccount = new Label();
            btnRegister = new Button();
            rbClient = new RadioButton();
            rbFreelancer = new RadioButton();
            lblAccountType = new Label();
            lblConfirmPassword = new Label();
            lblPassword = new Label();
            lblPhoneNumber = new Label();
            lblEmail = new Label();
            lblUsername = new Label();
            lblFullName = new Label();
            lblSkills = new Label();
            clbSkills = new CheckedListBox();
            panel1.SuspendLayout();
            pnlFreelancerFields.SuspendLayout();
            pnlClientFields.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Transparent;
            lblTitle.Location = new Point(312, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(206, 43);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Registration";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnShowPassword);
            panel1.Controls.Add(pnlFreelancerFields);
            panel1.Controls.Add(pnlClientFields);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(txtConfirmPassword);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(txtPhoneNumber);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(txtFullName);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(lblAlreadyAccount);
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(rbClient);
            panel1.Controls.Add(rbFreelancer);
            panel1.Controls.Add(lblAccountType);
            panel1.Controls.Add(lblConfirmPassword);
            panel1.Controls.Add(lblPassword);
            panel1.Controls.Add(lblPhoneNumber);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblUsername);
            panel1.Controls.Add(lblFullName);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(372, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(869, 678);
            panel1.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackColor = Color.SlateBlue;
            button2.Font = new Font("Times New Roman", 12F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(524, 352);
            button2.Name = "button2";
            button2.Size = new Size(87, 30);
            button2.TabIndex = 22;
            button2.Text = "👁";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackColor = Color.SlateBlue;
            btnShowPassword.Font = new Font("Times New Roman", 12F);
            btnShowPassword.ForeColor = Color.Transparent;
            btnShowPassword.Location = new Point(522, 303);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(94, 29);
            btnShowPassword.TabIndex = 21;
            btnShowPassword.Text = "👁";
            btnShowPassword.UseVisualStyleBackColor = false;
            btnShowPassword.Click += btnShowPassword_Click;
            // 
            // pnlFreelancerFields
            // 
            pnlFreelancerFields.Controls.Add(clbSkills);
            pnlFreelancerFields.Controls.Add(lblSkills);
            pnlFreelancerFields.Controls.Add(label5);
            pnlFreelancerFields.Controls.Add(txtInterests);
            pnlFreelancerFields.Controls.Add(txtExpertise);
            pnlFreelancerFields.Controls.Add(textBio);
            pnlFreelancerFields.Controls.Add(label4);
            pnlFreelancerFields.Controls.Add(label3);
            pnlFreelancerFields.Location = new Point(11, 440);
            pnlFreelancerFields.Name = "pnlFreelancerFields";
            pnlFreelancerFields.Size = new Size(841, 137);
            pnlFreelancerFields.TabIndex = 4;
            pnlFreelancerFields.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(0, 57);
            label5.Name = "label5";
            label5.Size = new Size(142, 35);
            label5.TabIndex = 2;
            label5.Text = "Interests :";
            // 
            // txtInterests
            // 
            txtInterests.BackColor = Color.SlateBlue;
            txtInterests.Font = new Font("Times New Roman", 12F);
            txtInterests.ForeColor = Color.White;
            txtInterests.Location = new Point(148, 62);
            txtInterests.Name = "txtInterests";
            txtInterests.Size = new Size(262, 30);
            txtInterests.TabIndex = 21;
            // 
            // txtExpertise
            // 
            txtExpertise.BackColor = Color.SlateBlue;
            txtExpertise.Font = new Font("Times New Roman", 12F);
            txtExpertise.ForeColor = Color.White;
            txtExpertise.Location = new Point(575, 10);
            txtExpertise.Name = "txtExpertise";
            txtExpertise.Size = new Size(250, 30);
            txtExpertise.TabIndex = 3;
            // 
            // textBio
            // 
            textBio.BackColor = Color.SlateBlue;
            textBio.Font = new Font("Times New Roman", 12F);
            textBio.ForeColor = Color.White;
            textBio.Location = new Point(134, 10);
            textBio.Name = "textBio";
            textBio.Size = new Size(276, 30);
            textBio.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(416, 10);
            label4.Name = "label4";
            label4.Size = new Size(152, 35);
            label4.TabIndex = 1;
            label4.Text = "Expertise :";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(54, 6);
            label3.Name = "label3";
            label3.Size = new Size(77, 35);
            label3.TabIndex = 0;
            label3.Text = "Bio :";
            // 
            // pnlClientFields
            // 
            pnlClientFields.Controls.Add(textBox1);
            pnlClientFields.Controls.Add(txtCompanyName);
            pnlClientFields.Controls.Add(label2);
            pnlClientFields.Controls.Add(label1);
            pnlClientFields.Location = new Point(11, 440);
            pnlClientFields.Name = "pnlClientFields";
            pnlClientFields.Size = new Size(713, 92);
            pnlClientFields.TabIndex = 20;
            pnlClientFields.Visible = false;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.SlateBlue;
            textBox1.Font = new Font("Times New Roman", 12F);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(276, 54);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(329, 30);
            textBox1.TabIndex = 3;
            // 
            // txtCompanyName
            // 
            txtCompanyName.BackColor = Color.SlateBlue;
            txtCompanyName.Font = new Font("Times New Roman", 12F);
            txtCompanyName.ForeColor = Color.White;
            txtCompanyName.Location = new Point(276, 13);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(329, 30);
            txtCompanyName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(134, 49);
            label2.Name = "label2";
            label2.Size = new Size(136, 35);
            label2.TabIndex = 1;
            label2.Text = "Address :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(42, 5);
            label1.Name = "label1";
            label1.Size = new Size(228, 35);
            label1.TabIndex = 0;
            label1.Text = "Company Name:";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.SlateBlue;
            btnBack.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(630, 629);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 39);
            btnBack.TabIndex = 19;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = Color.SlateBlue;
            txtConfirmPassword.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.ForeColor = Color.White;
            txtConfirmPassword.Location = new Point(287, 352);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(324, 30);
            txtConfirmPassword.TabIndex = 18;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.SlateBlue;
            txtPassword.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(287, 302);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(324, 30);
            txtPassword.TabIndex = 17;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.BackColor = Color.SlateBlue;
            txtPhoneNumber.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhoneNumber.ForeColor = Color.White;
            txtPhoneNumber.Location = new Point(287, 246);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(324, 30);
            txtPhoneNumber.TabIndex = 16;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.SlateBlue;
            txtEmail.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(287, 185);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(324, 30);
            txtEmail.TabIndex = 15;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.SlateBlue;
            txtUsername.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.White;
            txtUsername.Location = new Point(287, 131);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(324, 30);
            txtUsername.TabIndex = 14;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.SlateBlue;
            txtFullName.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.White;
            txtFullName.Location = new Point(287, 77);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(324, 30);
            txtFullName.TabIndex = 13;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.SlateBlue;
            btnLogin.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(515, 630);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(109, 39);
            btnLogin.TabIndex = 12;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblAlreadyAccount
            // 
            lblAlreadyAccount.AutoSize = true;
            lblAlreadyAccount.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAlreadyAccount.ForeColor = Color.Navy;
            lblAlreadyAccount.Location = new Point(205, 635);
            lblAlreadyAccount.Name = "lblAlreadyAccount";
            lblAlreadyAccount.Size = new Size(313, 33);
            lblAlreadyAccount.TabIndex = 11;
            lblAlreadyAccount.Text = "Already have an account ?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.SlateBlue;
            btnRegister.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(326, 576);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(192, 48);
            btnRegister.TabIndex = 10;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // rbClient
            // 
            rbClient.AutoSize = true;
            rbClient.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbClient.ForeColor = Color.Navy;
            rbClient.Location = new Point(495, 405);
            rbClient.Name = "rbClient";
            rbClient.Size = new Size(92, 29);
            rbClient.TabIndex = 9;
            rbClient.TabStop = true;
            rbClient.Text = "Client";
            rbClient.UseVisualStyleBackColor = true;
            rbClient.CheckedChanged += rbClient_CheckedChanged;
            // 
            // rbFreelancer
            // 
            rbFreelancer.AutoSize = true;
            rbFreelancer.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbFreelancer.ForeColor = Color.Navy;
            rbFreelancer.Location = new Point(299, 405);
            rbFreelancer.Name = "rbFreelancer";
            rbFreelancer.Size = new Size(142, 29);
            rbFreelancer.TabIndex = 8;
            rbFreelancer.TabStop = true;
            rbFreelancer.Text = "Freelancer";
            rbFreelancer.UseVisualStyleBackColor = true;
            rbFreelancer.CheckedChanged += rbFreelancer_CheckedChanged;
            // 
            // lblAccountType
            // 
            lblAccountType.AutoSize = true;
            lblAccountType.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccountType.ForeColor = Color.Navy;
            lblAccountType.Location = new Point(75, 397);
            lblAccountType.Name = "lblAccountType";
            lblAccountType.Size = new Size(206, 35);
            lblAccountType.TabIndex = 7;
            lblAccountType.Text = "Account Type :";
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPassword.ForeColor = Color.Navy;
            lblConfirmPassword.Location = new Point(11, 343);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(270, 35);
            lblConfirmPassword.TabIndex = 6;
            lblConfirmPassword.Text = "Confirm Password :";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.Navy;
            lblPassword.Location = new Point(126, 294);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(155, 35);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password :";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhoneNumber.ForeColor = Color.Navy;
            lblPhoneNumber.Location = new Point(58, 237);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(223, 35);
            lblPhoneNumber.TabIndex = 4;
            lblPhoneNumber.Text = "Phone Number :";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.Navy;
            lblEmail.Location = new Point(65, 176);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(216, 35);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email Address :";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.Navy;
            lblUsername.Location = new Point(122, 122);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(159, 35);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username :";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.Navy;
            lblFullName.Location = new Point(126, 71);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(155, 32);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name :";
            // 
            // lblSkills
            // 
            lblSkills.AutoSize = true;
            lblSkills.BackColor = Color.Transparent;
            lblSkills.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblSkills.ForeColor = Color.Navy;
            lblSkills.Location = new Point(467, 57);
            lblSkills.Name = "lblSkills";
            lblSkills.Size = new Size(101, 35);
            lblSkills.TabIndex = 22;
            lblSkills.Text = "Skills :";
            // 
            // clbSkills
            // 
            clbSkills.BackColor = Color.SlateBlue;
            clbSkills.CheckOnClick = true;
            clbSkills.Font = new Font("Times New Roman", 12F);
            clbSkills.ForeColor = Color.White;
            clbSkills.FormattingEnabled = true;
            clbSkills.Location = new Point(574, 54);
            clbSkills.Name = "clbSkills";
            clbSkills.Size = new Size(251, 70);
            clbSkills.TabIndex = 23;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1253, 685);
            Controls.Add(panel1);
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlFreelancerFields.ResumeLayout(false);
            pnlFreelancerFields.PerformLayout();
            pnlClientFields.ResumeLayout(false);
            pnlClientFields.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Panel panel1;
        private Label lblFullName;
        private Label lblPhoneNumber;
        private Label lblEmail;
        private Label lblUsername;
        private RadioButton rbClient;
        private RadioButton rbFreelancer;
        private Label label8;
        private Label label7;
        private Label lblPassword;
        private Button button2;
        private Label lblAlreadyAccount;
        private Button btnRegister;
        private TextBox txtConfirmPassword;
        private TextBox txtPassword;
        private TextBox txtPhoneNumber;
        private TextBox txtEmail;
        private TextBox txtUsername;
        private TextBox txtFullName;

        private Button btnLogin;
        private Button btnBack;

        private Label lblAccountType;
        private Label lblConfirmPassword;
        private Panel pnlClientFields;
        private Label label2;
        private Label label1;
        private TextBox textBox1;
        private TextBox txtCompanyName;
        private Panel pnlFreelancerFields;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtInterests;
        private TextBox txtExpertise;
        private TextBox textBio;
        private Button btnShowPassword;
        private Label lblSkills;
        private CheckedListBox clbSkills;
    }
}