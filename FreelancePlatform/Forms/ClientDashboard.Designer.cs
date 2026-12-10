namespace FreelancePlatform.Forms
{
    partial class ClientDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientDashboard));
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnProfile = new Button();
            btnReviews = new Button();
            btnCompleted = new Button();
            btnOngoing = new Button();
            btnProposals = new Button();
            btnFreelancers = new Button();
            btnMyProjects = new Button();
            btnPostProject = new Button();
            btnDashboard = new Button();
            lblClientTitle = new Label();
            pnlHeader = new Panel();
            lblWelcome = new Label();
            lblAppName = new Label();
            pnlMainContent = new Panel();
            lblRecentProjects = new Label();
            dgvRecentProjects = new DataGridView();
            pnlCompletedProjects = new Panel();
            lblCompletedText = new Label();
            lblCompletedCount = new Label();
            pnlOngoingProjects = new Panel();
            lblOngoingText = new Label();
            lblOngoingCount = new Label();
            pnlTotalProjects = new Panel();
            lblTotalProjectsText = new Label();
            lblTotalProjectsCount = new Label();
            btnQuickPostProject = new Button();
            lblDashboardSubtitle = new Label();
            lblDashboardTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlMainContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentProjects).BeginInit();
            pnlCompletedProjects.SuspendLayout();
            pnlOngoingProjects.SuspendLayout();
            pnlTotalProjects.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebar.BackColor = Color.DarkSlateBlue;
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnProfile);
            pnlSidebar.Controls.Add(btnReviews);
            pnlSidebar.Controls.Add(btnCompleted);
            pnlSidebar.Controls.Add(btnOngoing);
            pnlSidebar.Controls.Add(btnProposals);
            pnlSidebar.Controls.Add(btnFreelancers);
            pnlSidebar.Controls.Add(btnMyProjects);
            pnlSidebar.Controls.Add(btnPostProject);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblClientTitle);
            pnlSidebar.Location = new Point(148, 95);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 506);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(36, 438);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(169, 45);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "↪ Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnProfile
            // 
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnProfile.ForeColor = Color.White;
            btnProfile.Location = new Point(34, 391);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(171, 41);
            btnProfile.TabIndex = 3;
            btnProfile.Text = "👤 My Profile";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnReviews
            // 
            btnReviews.FlatStyle = FlatStyle.Flat;
            btnReviews.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnReviews.ForeColor = Color.White;
            btnReviews.Location = new Point(33, 344);
            btnReviews.Name = "btnReviews";
            btnReviews.Size = new Size(172, 41);
            btnReviews.TabIndex = 8;
            btnReviews.Text = "★ Reviews";
            btnReviews.UseVisualStyleBackColor = true;
            btnReviews.Click += btnReviews_Click;
            // 
            // btnCompleted
            // 
            btnCompleted.FlatStyle = FlatStyle.Flat;
            btnCompleted.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnCompleted.ForeColor = Color.White;
            btnCompleted.Location = new Point(34, 304);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(173, 34);
            btnCompleted.TabIndex = 7;
            btnCompleted.Text = "✓ Completed";
            btnCompleted.UseVisualStyleBackColor = true;
            btnCompleted.Click += btnCompleted_Click;
            // 
            // btnOngoing
            // 
            btnOngoing.FlatStyle = FlatStyle.Flat;
            btnOngoing.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnOngoing.ForeColor = Color.White;
            btnOngoing.Location = new Point(34, 264);
            btnOngoing.Name = "btnOngoing";
            btnOngoing.Size = new Size(173, 34);
            btnOngoing.TabIndex = 6;
            btnOngoing.Text = "⚙ Ongoing";
            btnOngoing.UseVisualStyleBackColor = true;
            btnOngoing.Click += btnOngoing_Click;
            // 
            // btnProposals
            // 
            btnProposals.FlatStyle = FlatStyle.Flat;
            btnProposals.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnProposals.ForeColor = Color.White;
            btnProposals.Location = new Point(34, 221);
            btnProposals.Name = "btnProposals";
            btnProposals.Size = new Size(173, 37);
            btnProposals.TabIndex = 5;
            btnProposals.Text = "📄 Proposals";
            btnProposals.UseVisualStyleBackColor = true;
            btnProposals.Click += btnProposals_Click;
            // 
            // btnFreelancers
            // 
            btnFreelancers.FlatStyle = FlatStyle.Flat;
            btnFreelancers.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnFreelancers.ForeColor = Color.White;
            btnFreelancers.Location = new Point(36, 178);
            btnFreelancers.Name = "btnFreelancers";
            btnFreelancers.Size = new Size(169, 37);
            btnFreelancers.TabIndex = 4;
            btnFreelancers.Text = "👥 Freelancers";
            btnFreelancers.UseVisualStyleBackColor = true;
            btnFreelancers.Click += btnFreelancers_Click;
            // 
            // btnMyProjects
            // 
            btnMyProjects.FlatStyle = FlatStyle.Flat;
            btnMyProjects.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnMyProjects.ForeColor = Color.White;
            btnMyProjects.Location = new Point(34, 134);
            btnMyProjects.Name = "btnMyProjects";
            btnMyProjects.Size = new Size(171, 38);
            btnMyProjects.TabIndex = 3;
            btnMyProjects.Text = "📁 My Projects";
            btnMyProjects.UseVisualStyleBackColor = true;
            btnMyProjects.Click += btnMyProjects_Click;
            // 
            // btnPostProject
            // 
            btnPostProject.FlatStyle = FlatStyle.Flat;
            btnPostProject.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnPostProject.ForeColor = Color.White;
            btnPostProject.Location = new Point(34, 99);
            btnPostProject.Name = "btnPostProject";
            btnPostProject.Size = new Size(172, 29);
            btnPostProject.TabIndex = 2;
            btnPostProject.Text = "+ Post Project";
            btnPostProject.UseVisualStyleBackColor = true;
            btnPostProject.Click += btnPostProject_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(35, 55);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(172, 38);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "🏠 Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblClientTitle
            // 
            lblClientTitle.AutoSize = true;
            lblClientTitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblClientTitle.ForeColor = Color.White;
            lblClientTitle.Location = new Point(66, 13);
            lblClientTitle.Name = "lblClientTitle";
            lblClientTitle.Size = new Size(101, 39);
            lblClientTitle.TabIndex = 0;
            lblClientTitle.Text = "Client";
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.Transparent;
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblAppName);
            pnlHeader.Location = new Point(148, 9);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1037, 80);
            pnlHeader.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Times New Roman", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.Navy;
            lblWelcome.Location = new Point(602, 29);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(150, 34);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome , ";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Times New Roman", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.Navy;
            lblAppName.Location = new Point(20, 29);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(257, 34);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Freelance Platform";
            // 
            // pnlMainContent
            // 
            pnlMainContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainContent.BackColor = Color.Lavender;
            pnlMainContent.Controls.Add(lblRecentProjects);
            pnlMainContent.Controls.Add(dgvRecentProjects);
            pnlMainContent.Controls.Add(pnlCompletedProjects);
            pnlMainContent.Controls.Add(pnlOngoingProjects);
            pnlMainContent.Controls.Add(pnlTotalProjects);
            pnlMainContent.Controls.Add(btnQuickPostProject);
            pnlMainContent.Controls.Add(lblDashboardSubtitle);
            pnlMainContent.Controls.Add(lblDashboardTitle);
            pnlMainContent.Location = new Point(404, 95);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(781, 506);
            pnlMainContent.TabIndex = 2;
            // 
            // lblRecentProjects
            // 
            lblRecentProjects.AutoSize = true;
            lblRecentProjects.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentProjects.ForeColor = Color.Navy;
            lblRecentProjects.Location = new Point(247, 264);
            lblRecentProjects.Name = "lblRecentProjects";
            lblRecentProjects.Size = new Size(221, 35);
            lblRecentProjects.TabIndex = 7;
            lblRecentProjects.Text = " Recent Projects";
            // 
            // dgvRecentProjects
            // 
            dgvRecentProjects.AllowUserToAddRows = false;
            dgvRecentProjects.AllowUserToDeleteRows = false;
            dgvRecentProjects.AllowUserToResizeColumns = false;
            dgvRecentProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentProjects.BackgroundColor = Color.Lavender;
            dgvRecentProjects.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentProjects.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvRecentProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentProjects.EnableHeadersVisualStyles = false;
            dgvRecentProjects.Location = new Point(3, 302);
            dgvRecentProjects.MultiSelect = false;
            dgvRecentProjects.Name = "dgvRecentProjects";
            dgvRecentProjects.ReadOnly = true;
            dgvRecentProjects.RowHeadersVisible = false;
            dgvRecentProjects.RowHeadersWidth = 51;
            dgvRecentProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentProjects.Size = new Size(775, 188);
            dgvRecentProjects.TabIndex = 6;
            // 
            // pnlCompletedProjects
            // 
            pnlCompletedProjects.BorderStyle = BorderStyle.FixedSingle;
            pnlCompletedProjects.Controls.Add(lblCompletedText);
            pnlCompletedProjects.Controls.Add(lblCompletedCount);
            pnlCompletedProjects.Location = new Point(500, 124);
            pnlCompletedProjects.Name = "pnlCompletedProjects";
            pnlCompletedProjects.Size = new Size(278, 125);
            pnlCompletedProjects.TabIndex = 5;
            // 
            // lblCompletedText
            // 
            lblCompletedText.AutoSize = true;
            lblCompletedText.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedText.ForeColor = Color.Navy;
            lblCompletedText.Location = new Point(3, 69);
            lblCompletedText.Name = "lblCompletedText";
            lblCompletedText.Size = new Size(265, 35);
            lblCompletedText.TabIndex = 1;
            lblCompletedText.Text = "Completed Projects";
            // 
            // lblCompletedCount
            // 
            lblCompletedCount.AutoSize = true;
            lblCompletedCount.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedCount.ForeColor = Color.Navy;
            lblCompletedCount.Location = new Point(122, 15);
            lblCompletedCount.Name = "lblCompletedCount";
            lblCompletedCount.Size = new Size(28, 32);
            lblCompletedCount.TabIndex = 0;
            lblCompletedCount.Text = "0";
            // 
            // pnlOngoingProjects
            // 
            pnlOngoingProjects.BorderStyle = BorderStyle.FixedSingle;
            pnlOngoingProjects.Controls.Add(lblOngoingText);
            pnlOngoingProjects.Controls.Add(lblOngoingCount);
            pnlOngoingProjects.Location = new Point(243, 124);
            pnlOngoingProjects.Name = "pnlOngoingProjects";
            pnlOngoingProjects.Size = new Size(242, 125);
            pnlOngoingProjects.TabIndex = 4;
            // 
            // lblOngoingText
            // 
            lblOngoingText.AutoSize = true;
            lblOngoingText.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOngoingText.ForeColor = Color.Navy;
            lblOngoingText.Location = new Point(3, 69);
            lblOngoingText.Name = "lblOngoingText";
            lblOngoingText.Size = new Size(234, 35);
            lblOngoingText.TabIndex = 1;
            lblOngoingText.Text = "Ongoing Projects";
            // 
            // lblOngoingCount
            // 
            lblOngoingCount.AutoSize = true;
            lblOngoingCount.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOngoingCount.ForeColor = Color.Navy;
            lblOngoingCount.Location = new Point(116, 15);
            lblOngoingCount.Name = "lblOngoingCount";
            lblOngoingCount.Size = new Size(28, 32);
            lblOngoingCount.TabIndex = 0;
            lblOngoingCount.Text = "0";
            // 
            // pnlTotalProjects
            // 
            pnlTotalProjects.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalProjects.Controls.Add(lblTotalProjectsText);
            pnlTotalProjects.Controls.Add(lblTotalProjectsCount);
            pnlTotalProjects.Location = new Point(3, 124);
            pnlTotalProjects.Name = "pnlTotalProjects";
            pnlTotalProjects.Size = new Size(224, 125);
            pnlTotalProjects.TabIndex = 3;
            // 
            // lblTotalProjectsText
            // 
            lblTotalProjectsText.AutoSize = true;
            lblTotalProjectsText.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalProjectsText.ForeColor = Color.Navy;
            lblTotalProjectsText.Location = new Point(18, 69);
            lblTotalProjectsText.Name = "lblTotalProjectsText";
            lblTotalProjectsText.Size = new Size(190, 35);
            lblTotalProjectsText.TabIndex = 1;
            lblTotalProjectsText.Text = "Total Projects";
            // 
            // lblTotalProjectsCount
            // 
            lblTotalProjectsCount.AutoSize = true;
            lblTotalProjectsCount.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalProjectsCount.ForeColor = Color.Navy;
            lblTotalProjectsCount.Location = new Point(97, 15);
            lblTotalProjectsCount.Name = "lblTotalProjectsCount";
            lblTotalProjectsCount.Size = new Size(28, 32);
            lblTotalProjectsCount.TabIndex = 0;
            lblTotalProjectsCount.Text = "0";
            // 
            // btnQuickPostProject
            // 
            btnQuickPostProject.BackColor = Color.DarkSlateBlue;
            btnQuickPostProject.FlatStyle = FlatStyle.Flat;
            btnQuickPostProject.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnQuickPostProject.ForeColor = Color.White;
            btnQuickPostProject.Location = new Point(541, 17);
            btnQuickPostProject.Name = "btnQuickPostProject";
            btnQuickPostProject.Size = new Size(209, 41);
            btnQuickPostProject.TabIndex = 2;
            btnQuickPostProject.Text = " + Post New Project  ";
            btnQuickPostProject.UseVisualStyleBackColor = false;
            btnQuickPostProject.Click += btnQuickPostProject_Click;
            // 
            // lblDashboardSubtitle
            // 
            lblDashboardSubtitle.AutoSize = true;
            lblDashboardSubtitle.Font = new Font("Times New Roman", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDashboardSubtitle.ForeColor = Color.Navy;
            lblDashboardSubtitle.Location = new Point(16, 55);
            lblDashboardSubtitle.Name = "lblDashboardSubtitle";
            lblDashboardSubtitle.Size = new Size(446, 26);
            lblDashboardSubtitle.TabIndex = 1;
            lblDashboardSubtitle.Text = "Manage your projects and freelance activities.";
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.ForeColor = Color.Navy;
            lblDashboardTitle.Location = new Point(16, 13);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(178, 38);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Dashboard";
            // 
            // ClientDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1232, 613);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Name = "ClientDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientDashboard";
            WindowState = FormWindowState.Maximized;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMainContent.ResumeLayout(false);
            pnlMainContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentProjects).EndInit();
            pnlCompletedProjects.ResumeLayout(false);
            pnlCompletedProjects.PerformLayout();
            pnlOngoingProjects.ResumeLayout(false);
            pnlOngoingProjects.PerformLayout();
            pnlTotalProjects.ResumeLayout(false);
            pnlTotalProjects.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlMainContent;
        private Label lblAppName;
        private Label lblWelcome;
        private Label lblClientTitle;
        private Button btnLogout;
        private Button btnProfile;
        private Button btnReviews;
        private Button btnCompleted;
        private Button btnOngoing;
        private Button btnProposals;
        private Button btnFreelancers;
        private Button btnMyProjects;
        private Button btnPostProject;
        private Button btnDashboard;
        private Label lblDashboardTitle;
        private Label lblDashboardSubtitle;
        private Button btnQuickPostProject;
        private Panel pnlOngoingProjects;
        private Panel pnlTotalProjects;
        private Panel pnlCompletedProjects;
        private Label lblTotalProjectsText;
        private Label lblTotalProjectsCount;
        private Label lblCompletedText;
        private Label lblCompletedCount;
        private Label lblOngoingText;
        private Label lblOngoingCount;
        private DataGridView dgvRecentProjects;
        private Label lblRecentProjects;
    }
}