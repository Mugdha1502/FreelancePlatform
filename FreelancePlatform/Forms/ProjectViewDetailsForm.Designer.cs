namespace FreelancePlatform.Forms
{
    partial class ProjectViewDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectViewDetailsForm));
            panel1 = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblProjectTitle = new Label();
            lblDescription = new Label();
            lblBudget = new Label();
            lblDeadline = new Label();
            lblDatePosted = new Label();
            lblStatus = new Label();
            btnSubmitProposal = new Button();
            btnBack = new Button();
            lblProjectTitleValue = new Label();
            lblDescriptionValue = new Label();
            lblBugdetValue = new Label();
            lblDeadlineValue = new Label();
            lblDatePostedValue = new Label();
            lblStatusValue = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(lblStatusValue);
            panel1.Controls.Add(lblDatePostedValue);
            panel1.Controls.Add(lblDeadlineValue);
            panel1.Controls.Add(lblBugdetValue);
            panel1.Controls.Add(lblDescriptionValue);
            panel1.Controls.Add(lblProjectTitleValue);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnSubmitProposal);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(lblDatePosted);
            panel1.Controls.Add(lblDeadline);
            panel1.Controls.Add(lblBudget);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(lblProjectTitle);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(141, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1034, 703);
            panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(348, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(290, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Project Details";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(295, 63);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(399, 33);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View complete project information";
            // 
            // lblProjectTitle
            // 
            lblProjectTitle.AutoSize = true;
            lblProjectTitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProjectTitle.ForeColor = Color.Navy;
            lblProjectTitle.Location = new Point(105, 123);
            lblProjectTitle.Name = "lblProjectTitle";
            lblProjectTitle.Size = new Size(215, 38);
            lblProjectTitle.TabIndex = 2;
            lblProjectTitle.Text = "Project Title :";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            lblDescription.ForeColor = Color.Navy;
            lblDescription.Location = new Point(116, 195);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(204, 38);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description :";
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            lblBudget.ForeColor = Color.Navy;
            lblBudget.Location = new Point(179, 320);
            lblBudget.Name = "lblBudget";
            lblBudget.Size = new Size(141, 38);
            lblBudget.TabIndex = 4;
            lblBudget.Text = "Budget :";
            // 
            // lblDeadline
            // 
            lblDeadline.AutoSize = true;
            lblDeadline.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            lblDeadline.ForeColor = Color.Navy;
            lblDeadline.Location = new Point(155, 411);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(165, 38);
            lblDeadline.TabIndex = 5;
            lblDeadline.Text = "Deadline :";
            // 
            // lblDatePosted
            // 
            lblDatePosted.AutoSize = true;
            lblDatePosted.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            lblDatePosted.ForeColor = Color.Navy;
            lblDatePosted.Location = new Point(116, 482);
            lblDatePosted.Name = "lblDatePosted";
            lblDatePosted.Size = new Size(210, 38);
            lblDatePosted.TabIndex = 6;
            lblDatePosted.Text = "Date Posted :";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Navy;
            lblStatus.Location = new Point(199, 545);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(127, 38);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status :";
            // 
            // btnSubmitProposal
            // 
            btnSubmitProposal.BackColor = Color.DarkSlateBlue;
            btnSubmitProposal.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmitProposal.ForeColor = Color.White;
            btnSubmitProposal.Location = new Point(361, 617);
            btnSubmitProposal.Name = "btnSubmitProposal";
            btnSubmitProposal.Size = new Size(286, 48);
            btnSubmitProposal.TabIndex = 8;
            btnSubmitProposal.Text = "Submit Proposal";
            btnSubmitProposal.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(685, 617);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(124, 44);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // lblProjectTitleValue
            // 
            lblProjectTitleValue.AutoSize = true;
            lblProjectTitleValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProjectTitleValue.ForeColor = Color.Navy;
            lblProjectTitleValue.Location = new Point(348, 126);
            lblProjectTitleValue.Name = "lblProjectTitleValue";
            lblProjectTitleValue.Size = new Size(0, 35);
            lblProjectTitleValue.TabIndex = 10;
            // 
            // lblDescriptionValue
            // 
            lblDescriptionValue.AutoSize = true;
            lblDescriptionValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblDescriptionValue.ForeColor = Color.Navy;
            lblDescriptionValue.Location = new Point(348, 198);
            lblDescriptionValue.Name = "lblDescriptionValue";
            lblDescriptionValue.Size = new Size(0, 35);
            lblDescriptionValue.TabIndex = 11;
            // 
            // lblBugdetValue
            // 
            lblBugdetValue.AutoSize = true;
            lblBugdetValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblBugdetValue.ForeColor = Color.Navy;
            lblBugdetValue.Location = new Point(348, 322);
            lblBugdetValue.Name = "lblBugdetValue";
            lblBugdetValue.Size = new Size(0, 35);
            lblBugdetValue.TabIndex = 12;
            // 
            // lblDeadlineValue
            // 
            lblDeadlineValue.AutoSize = true;
            lblDeadlineValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblDeadlineValue.ForeColor = Color.Navy;
            lblDeadlineValue.Location = new Point(348, 411);
            lblDeadlineValue.Name = "lblDeadlineValue";
            lblDeadlineValue.Size = new Size(0, 35);
            lblDeadlineValue.TabIndex = 13;
            // 
            // lblDatePostedValue
            // 
            lblDatePostedValue.AutoSize = true;
            lblDatePostedValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblDatePostedValue.ForeColor = Color.Navy;
            lblDatePostedValue.Location = new Point(348, 482);
            lblDatePostedValue.Name = "lblDatePostedValue";
            lblDatePostedValue.Size = new Size(0, 35);
            lblDatePostedValue.TabIndex = 14;
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblStatusValue.ForeColor = Color.Navy;
            lblStatusValue.Location = new Point(348, 548);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(0, 35);
            lblStatusValue.TabIndex = 15;
            // 
            // ProjectViewDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1304, 727);
            Controls.Add(panel1);
            Name = "ProjectViewDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProjectViewDetailsForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblProjectTitle;
        private Label lblSubtitle;
        private Label lblTitle;
        private Button btnBack;
        private Button btnSubmitProposal;
        private Label lblStatus;
        private Label lblDatePosted;
        private Label lblDeadline;
        private Label lblBudget;
        private Label lblDescription;
        private Label lblDeadlineValue;
        private Label lblBugdetValue;
        private Label lblDescriptionValue;
        private Label lblProjectTitleValue;
        private Label lblStatusValue;
        private Label lblDatePostedValue;
    }
}