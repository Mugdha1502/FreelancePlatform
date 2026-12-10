namespace FreelancePlatform
{
    partial class WelcomeForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WelcomeForm));
            pnlMain = new Panel();
            btnLogin = new Button();
            lblTitle = new Label();
            btnCreateAccount = new Button();
            labelType = new Label();
            lblSubtitle = new Label();
            lblDescription = new Label();
            pnlMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.None;
            pnlMain.BackColor = Color.Transparent;
            pnlMain.Controls.Add(btnLogin);
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Controls.Add(btnCreateAccount);
            pnlMain.Controls.Add(labelType);
            pnlMain.Controls.Add(lblSubtitle);
            pnlMain.Controls.Add(lblDescription);
            pnlMain.Location = new Point(789, 94);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(518, 556);
            pnlMain.TabIndex = 0;
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.None;
            btnLogin.BackColor = Color.Navy;
            btnLogin.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(351, 433);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(100, 40);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.GhostWhite;
            lblTitle.Location = new Point(6, 265);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(515, 63);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Freelance Platform";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.Anchor = AnchorStyles.None;
            btnCreateAccount.BackColor = Color.Navy;
            btnCreateAccount.Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateAccount.ForeColor = Color.Transparent;
            btnCreateAccount.Location = new Point(183, 387);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(150, 40);
            btnCreateAccount.TabIndex = 8;
            btnCreateAccount.Text = "Create Account";
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // labelType
            // 
            labelType.Anchor = AnchorStyles.None;
            labelType.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelType.ForeColor = Color.MediumBlue;
            labelType.Location = new Point(60, 430);
            labelType.Name = "labelType";
            labelType.Size = new Size(273, 42);
            labelType.TabIndex = 5;
            labelType.Text = "Already have an Account ?";
            labelType.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Algerian", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.MediumSlateBlue;
            lblSubtitle.Location = new Point(3, 328);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(515, 56);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Connect.Collaborate.Complete";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.Navy;
            lblDescription.Location = new Point(3, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(512, 163);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "A platform where talent meets opportunity.\nFind work, hire talent and build together.";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1348, 721);
            Controls.Add(pnlMain);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FreelancePlatform";
            WindowState = FormWindowState.Maximized;
            pnlMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain;
        private Label lblTitle;
        private Button btnLogin;
        private Label labelType;
        private Label lblDescription;
        private Label lblSubtitle;
        private Button btnCreateAccount;
    }
}
