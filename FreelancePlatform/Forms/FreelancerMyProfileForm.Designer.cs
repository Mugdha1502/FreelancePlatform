namespace FreelancePlatform.Forms
{
    partial class FreelancerMyProfileForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancerMyProfileForm));
            pnlMyProfile = new Panel();
            lblTitle = new Label();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            txtBio = new TextBox();
            txtExpertise = new TextBox();
            txtInterests = new TextBox();
            clbSkills = new CheckedListBox();
            btnBack = new Button();
            btnSave = new Button();
            pnlMyProfile.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMyProfile
            // 
            pnlMyProfile.BackColor = Color.Transparent;
            pnlMyProfile.Controls.Add(btnSave);
            pnlMyProfile.Controls.Add(btnBack);
            pnlMyProfile.Controls.Add(clbSkills);
            pnlMyProfile.Controls.Add(txtInterests);
            pnlMyProfile.Controls.Add(txtExpertise);
            pnlMyProfile.Controls.Add(txtBio);
            pnlMyProfile.Controls.Add(txtEmail);
            pnlMyProfile.Controls.Add(txtFullName);
            pnlMyProfile.Controls.Add(lblTitle);
            pnlMyProfile.Location = new Point(136, 5);
            pnlMyProfile.Name = "pnlMyProfile";
            pnlMyProfile.Size = new Size(1097, 697);
            pnlMyProfile.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(417, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(217, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Profile";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.DarkSlateBlue;
            txtFullName.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.White;
            txtFullName.Location = new Point(186, 89);
            txtFullName.Name = "txtFullName";
            txtFullName.ReadOnly = true;
            txtFullName.Size = new Size(699, 42);
            txtFullName.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.DarkSlateBlue;
            txtEmail.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(186, 157);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(699, 42);
            txtEmail.TabIndex = 2;
            // 
            // txtBio
            // 
            txtBio.BackColor = Color.DarkSlateBlue;
            txtBio.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBio.ForeColor = Color.White;
            txtBio.Location = new Point(186, 228);
            txtBio.Multiline = true;
            txtBio.Name = "txtBio";
            txtBio.Size = new Size(699, 99);
            txtBio.TabIndex = 3;
            // 
            // txtExpertise
            // 
            txtExpertise.BackColor = Color.DarkSlateBlue;
            txtExpertise.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtExpertise.ForeColor = Color.White;
            txtExpertise.Location = new Point(186, 350);
            txtExpertise.Multiline = true;
            txtExpertise.Name = "txtExpertise";
            txtExpertise.Size = new Size(699, 61);
            txtExpertise.TabIndex = 4;
            // 
            // txtInterests
            // 
            txtInterests.BackColor = Color.DarkSlateBlue;
            txtInterests.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtInterests.ForeColor = Color.White;
            txtInterests.Location = new Point(186, 435);
            txtInterests.Multiline = true;
            txtInterests.Name = "txtInterests";
            txtInterests.Size = new Size(699, 51);
            txtInterests.TabIndex = 5;
            txtInterests.TextChanged += txtInterests_TextChanged;
            // 
            // clbSkills
            // 
            clbSkills.BackColor = Color.DarkSlateBlue;
            clbSkills.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clbSkills.ForeColor = Color.White;
            clbSkills.FormattingEnabled = true;
            clbSkills.Location = new Point(186, 502);
            clbSkills.Name = "clbSkills";
            clbSkills.Size = new Size(699, 106);
            clbSkills.TabIndex = 6;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(664, 628);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 46);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkSlateBlue;
            btnSave.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(445, 628);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(109, 46);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save Changes";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // FreelancerMyProfileForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1344, 714);
            Controls.Add(pnlMyProfile);
            Name = "FreelancerMyProfileForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FreelancerMyProfileForm";
            WindowState = FormWindowState.Maximized;
            pnlMyProfile.ResumeLayout(false);
            pnlMyProfile.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMyProfile;
        private TextBox txtBio;
        private TextBox txtEmail;
        private TextBox txtFullName;
        private Label lblTitle;
        private TextBox txtInterests;
        private TextBox txtExpertise;
        private CheckedListBox clbSkills;
        private Button btnBack;
        private Button btnSave;
    }
}