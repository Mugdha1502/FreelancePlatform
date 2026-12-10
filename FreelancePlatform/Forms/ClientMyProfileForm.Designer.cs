namespace FreelancePlatform.Forms
{
    partial class ClientMyProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientMyProfileForm));
            pnlClientProfile = new Panel();
            btnBack = new Button();
            btnSaveChanges = new Button();
            txtAddrees = new TextBox();
            txtCompanyName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtEmail = new TextBox();
            txtFullName = new TextBox();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlClientProfile.SuspendLayout();
            SuspendLayout();
            // 
            // pnlClientProfile
            // 
            pnlClientProfile.BackColor = Color.Transparent;
            pnlClientProfile.Controls.Add(btnBack);
            pnlClientProfile.Controls.Add(btnSaveChanges);
            pnlClientProfile.Controls.Add(txtAddrees);
            pnlClientProfile.Controls.Add(txtCompanyName);
            pnlClientProfile.Controls.Add(txtPhoneNumber);
            pnlClientProfile.Controls.Add(txtEmail);
            pnlClientProfile.Controls.Add(txtFullName);
            pnlClientProfile.Controls.Add(lblSubtitle);
            pnlClientProfile.Controls.Add(lblTitle);
            pnlClientProfile.Location = new Point(73, 12);
            pnlClientProfile.Name = "pnlClientProfile";
            pnlClientProfile.Size = new Size(1177, 669);
            pnlClientProfile.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(671, 488);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(143, 55);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.BackColor = Color.DarkSlateBlue;
            btnSaveChanges.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(391, 488);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(211, 55);
            btnSaveChanges.TabIndex = 7;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = false;
            // 
            // txtAddrees
            // 
            txtAddrees.BackColor = Color.DarkSlateBlue;
            txtAddrees.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtAddrees.ForeColor = Color.White;
            txtAddrees.Location = new Point(158, 419);
            txtAddrees.Name = "txtAddrees";
            txtAddrees.Size = new Size(858, 39);
            txtAddrees.TabIndex = 6;
            txtAddrees.TextChanged += textBox1_TextChanged;
            // 
            // txtCompanyName
            // 
            txtCompanyName.BackColor = Color.DarkSlateBlue;
            txtCompanyName.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtCompanyName.ForeColor = Color.White;
            txtCompanyName.Location = new Point(158, 334);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(858, 39);
            txtCompanyName.TabIndex = 5;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.BackColor = Color.DarkSlateBlue;
            txtPhoneNumber.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtPhoneNumber.ForeColor = Color.White;
            txtPhoneNumber.Location = new Point(158, 257);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.ReadOnly = true;
            txtPhoneNumber.Size = new Size(858, 39);
            txtPhoneNumber.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.DarkSlateBlue;
            txtEmail.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(158, 187);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(858, 39);
            txtEmail.TabIndex = 3;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.DarkSlateBlue;
            txtFullName.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.White;
            txtFullName.Location = new Point(158, 112);
            txtFullName.Name = "txtFullName";
            txtFullName.ReadOnly = true;
            txtFullName.Size = new Size(858, 39);
            txtFullName.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(333, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(481, 33);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and update your profile information";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(458, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(217, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Profile";
            // 
            // ClientMyProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1334, 731);
            Controls.Add(pnlClientProfile);
            Name = "ClientMyProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientMyProfileForm";
            WindowState = FormWindowState.Maximized;
            pnlClientProfile.ResumeLayout(false);
            pnlClientProfile.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClientProfile;
        private TextBox txtEmail;
        private TextBox txtFullName;
        private Label lblSubtitle;
        private Label lblTitle;
        private TextBox txtAddrees;
        private TextBox txtCompanyName;
        private TextBox txtPhoneNumber;
        private Button btnBack;
        private Button btnSaveChanges;
    }
}