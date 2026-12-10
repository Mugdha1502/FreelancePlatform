namespace FreelancePlatform.Forms
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            pnlLogin = new Panel();
            btnRegister = new Button();
            btnLogin = new Button();
            btnBack = new Button();
            textBox1 = new TextBox();
            txtUsername = new TextBox();
            lblNoAccount = new Label();
            lblPassword = new Label();
            lblUsername = new Label();
            lblTitle = new Label();
            btnShowPassword = new Button();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.Anchor = AnchorStyles.None;
            pnlLogin.BackColor = Color.Transparent;
            pnlLogin.Controls.Add(btnShowPassword);
            pnlLogin.Controls.Add(btnRegister);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(btnBack);
            pnlLogin.Controls.Add(textBox1);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblNoAccount);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Location = new Point(223, 128);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(871, 485);
            pnlLogin.TabIndex = 0;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.SlateBlue;
            btnRegister.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(442, 346);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(269, 41);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnCreateAccount_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.SlateBlue;
            btnLogin.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(422, 265);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(124, 43);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.SlateBlue;
            btnBack.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(623, 265);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(111, 43);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.SlateBlue;
            textBox1.Font = new Font("Times New Roman", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(422, 189);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(312, 42);
            textBox1.TabIndex = 5;
            textBox1.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.SlateBlue;
            txtUsername.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.White;
            txtUsername.Location = new Point(421, 86);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(313, 42);
            txtUsername.TabIndex = 4;
            // 
            // lblNoAccount
            // 
            lblNoAccount.AutoSize = true;
            lblNoAccount.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNoAccount.ForeColor = Color.SlateBlue;
            lblNoAccount.Location = new Point(149, 354);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(287, 33);
            lblNoAccount.TabIndex = 3;
            lblNoAccount.Text = "Don't have an account ?";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.Navy;
            lblPassword.Location = new Point(186, 193);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(185, 38);
            lblPassword.TabIndex = 2;
            lblPassword.Text = " Password :";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.Navy;
            lblUsername.Location = new Point(186, 90);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(185, 38);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username :";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(421, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(117, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Login";
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackColor = Color.SlateBlue;
            btnShowPassword.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowPassword.ForeColor = Color.Transparent;
            btnShowPassword.Location = new Point(640, 189);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(94, 42);
            btnShowPassword.TabIndex = 9;
            btnShowPassword.Text = "👁";
            btnShowPassword.UseVisualStyleBackColor = false;
            btnShowPassword.Click += btnShowPassword_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1377, 787);
            Controls.Add(pnlLogin);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            WindowState = FormWindowState.Maximized;
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblNoAccount;

        private TextBox txtUsername;
        private TextBox textBox1;

        private Button btnBack;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnShowPassword;
    }
}