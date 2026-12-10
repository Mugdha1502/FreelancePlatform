namespace FreelancePlatform.Forms
{
    partial class FreelancerDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancerDashboard));
            pnlHeader = new Panel();
            lblWelcome = new Label();
            lblAppName = new Label();
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnProfile = new Button();
            btnPortfolio = new Button();
            btnReview = new Button();
            btnCompletedProjects = new Button();
            btnOngoingProjects = new Button();
            btnMyProposals = new Button();
            btnAvailableProjects = new Button();
            btnDashboard = new Button();
            lblClientTitle = new Label();
            pnlMainContent = new Panel();
            lblRecentProjects = new Label();
            dgvRecentProjects = new DataGridView();
            pnlCompletedProjects = new Panel();
            lblOngoingProjectsText = new Label();
            lblCompletedCount = new Label();
            pnlOngoingProjects = new Panel();
            lblPendingProposalsText = new Label();
            lblOngoingCount = new Label();
            pnlTotalProjects = new Panel();
            lblAvaliablePRojectsText = new Label();
            lblTotalProjectsCount = new Label();
            lblDashboardSubtitle = new Label();
            lblDashboardTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlMainContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentProjects).BeginInit();
            pnlCompletedProjects.SuspendLayout();
            pnlOngoingProjects.SuspendLayout();
            pnlTotalProjects.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.Transparent;
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblAppName);
            pnlHeader.Location = new Point(107, 36);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1090, 80);
            pnlHeader.TabIndex = 2;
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
            // pnlSidebar
            // 
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebar.BackColor = Color.DarkSlateBlue;
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnProfile);
            pnlSidebar.Controls.Add(btnPortfolio);
            pnlSidebar.Controls.Add(btnReview);
            pnlSidebar.Controls.Add(btnCompletedProjects);
            pnlSidebar.Controls.Add(btnOngoingProjects);
            pnlSidebar.Controls.Add(btnMyProposals);
            pnlSidebar.Controls.Add(btnAvailableProjects);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblClientTitle);
            pnlSidebar.Location = new Point(107, 122);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(284, 506);
            pnlSidebar.TabIndex = 3;
            // 
            // btnLogout
            // 
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(36, 438);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(212, 45);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "↪ Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnProfile
            // 
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnProfile.ForeColor = Color.White;
            btnProfile.Location = new Point(34, 391);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(214, 41);
            btnProfile.TabIndex = 3;
            btnProfile.Text = "👤 My Profile";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click_1;
            // 
            // btnPortfolio
            // 
            btnPortfolio.FlatStyle = FlatStyle.Flat;
            btnPortfolio.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnPortfolio.ForeColor = Color.White;
            btnPortfolio.Location = new Point(33, 302);
            btnPortfolio.Name = "btnPortfolio";
            btnPortfolio.Size = new Size(215, 41);
            btnPortfolio.TabIndex = 8;
            btnPortfolio.Text = "📁 Portfolio";
            btnPortfolio.UseVisualStyleBackColor = true;
            
            // 
            // btnReview
            // 
            btnReview.FlatStyle = FlatStyle.Flat;
            btnReview.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnReview.ForeColor = Color.White;
            btnReview.Location = new Point(33, 351);
            btnReview.Name = "btnReview";
            btnReview.Size = new Size(214, 34);
            btnReview.TabIndex = 7;
            btnReview.Text = "★ Reviews";
            btnReview.UseVisualStyleBackColor = true;
            btnReview.Click += btnReview_Click;
            // 
            // btnCompletedProjects
            // 
            btnCompletedProjects.FlatStyle = FlatStyle.Flat;
            btnCompletedProjects.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnCompletedProjects.ForeColor = Color.White;
            btnCompletedProjects.Location = new Point(33, 241);
            btnCompletedProjects.Name = "btnCompletedProjects";
            btnCompletedProjects.Size = new Size(214, 37);
            btnCompletedProjects.TabIndex = 5;
            btnCompletedProjects.Text = "✓ Completed Projects";
            btnCompletedProjects.UseVisualStyleBackColor = true;
            // 
            // btnOngoingProjects
            // 
            btnOngoingProjects.FlatStyle = FlatStyle.Flat;
            btnOngoingProjects.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnOngoingProjects.ForeColor = Color.White;
            btnOngoingProjects.Location = new Point(33, 192);
            btnOngoingProjects.Name = "btnOngoingProjects";
            btnOngoingProjects.Size = new Size(215, 37);
            btnOngoingProjects.TabIndex = 4;
            btnOngoingProjects.Text = "⚙ Ongoing Projects";
            btnOngoingProjects.UseVisualStyleBackColor = true;
            btnOngoingProjects.Click += btnOngoingProjects_Click_1;
            // 
            // btnMyProposals
            // 
            btnMyProposals.FlatStyle = FlatStyle.Flat;
            btnMyProposals.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnMyProposals.ForeColor = Color.White;
            btnMyProposals.Location = new Point(34, 140);
            btnMyProposals.Name = "btnMyProposals";
            btnMyProposals.Size = new Size(214, 38);
            btnMyProposals.TabIndex = 3;
            btnMyProposals.Text = "📄 My Proposals";
            btnMyProposals.UseVisualStyleBackColor = true;
            // 
            // btnAvailableProjects
            // 
            btnAvailableProjects.FlatStyle = FlatStyle.Flat;
            btnAvailableProjects.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnAvailableProjects.ForeColor = Color.White;
            btnAvailableProjects.Location = new Point(34, 99);
            btnAvailableProjects.Name = "btnAvailableProjects";
            btnAvailableProjects.Size = new Size(214, 29);
            btnAvailableProjects.TabIndex = 2;
            btnAvailableProjects.Text = "🔍 Available Projects";
            btnAvailableProjects.UseVisualStyleBackColor = true;
           
            // 
            // btnDashboard
            // 
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(35, 55);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(213, 38);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "🏠 Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // lblClientTitle
            // 
            lblClientTitle.AutoSize = true;
            lblClientTitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblClientTitle.ForeColor = Color.White;
            lblClientTitle.Location = new Point(66, 13);
            lblClientTitle.Name = "lblClientTitle";
            lblClientTitle.Size = new Size(171, 39);
            lblClientTitle.TabIndex = 0;
            lblClientTitle.Text = "Freelancer";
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
            pnlMainContent.Controls.Add(lblDashboardSubtitle);
            pnlMainContent.Controls.Add(lblDashboardTitle);
            pnlMainContent.Location = new Point(397, 122);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(836, 506);
            pnlMainContent.TabIndex = 4;
            // 
            // lblRecentProjects
            // 
            lblRecentProjects.AutoSize = true;
            lblRecentProjects.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentProjects.ForeColor = Color.Navy;
            lblRecentProjects.Location = new Point(247, 264);
            lblRecentProjects.Name = "lblRecentProjects";
            lblRecentProjects.Size = new Size(358, 35);
            lblRecentProjects.TabIndex = 7;
            lblRecentProjects.Text = " Recent / Avaliable Projects";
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
            pnlCompletedProjects.Controls.Add(lblOngoingProjectsText);
            pnlCompletedProjects.Controls.Add(lblCompletedCount);
            pnlCompletedProjects.Location = new Point(546, 124);
            pnlCompletedProjects.Name = "pnlCompletedProjects";
            pnlCompletedProjects.Size = new Size(278, 125);
            pnlCompletedProjects.TabIndex = 5;
            // 
            // lblOngoingProjectsText
            // 
            lblOngoingProjectsText.AutoSize = true;
            lblOngoingProjectsText.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOngoingProjectsText.ForeColor = Color.Navy;
            lblOngoingProjectsText.Location = new Point(19, 69);
            lblOngoingProjectsText.Name = "lblOngoingProjectsText";
            lblOngoingProjectsText.Size = new Size(234, 35);
            lblOngoingProjectsText.TabIndex = 1;
            lblOngoingProjectsText.Text = "Ongoing Projects";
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
            pnlOngoingProjects.Controls.Add(lblPendingProposalsText);
            pnlOngoingProjects.Controls.Add(lblOngoingCount);
            pnlOngoingProjects.Location = new Point(275, 124);
            pnlOngoingProjects.Name = "pnlOngoingProjects";
            pnlOngoingProjects.Size = new Size(252, 125);
            pnlOngoingProjects.TabIndex = 4;
            // 
            // lblPendingProposalsText
            // 
            lblPendingProposalsText.AutoSize = true;
            lblPendingProposalsText.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingProposalsText.ForeColor = Color.Navy;
            lblPendingProposalsText.Location = new Point(3, 69);
            lblPendingProposalsText.Name = "lblPendingProposalsText";
            lblPendingProposalsText.Size = new Size(250, 35);
            lblPendingProposalsText.TabIndex = 1;
            lblPendingProposalsText.Text = "Pending Proposals";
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
            pnlTotalProjects.Controls.Add(lblAvaliablePRojectsText);
            pnlTotalProjects.Controls.Add(lblTotalProjectsCount);
            pnlTotalProjects.Location = new Point(3, 124);
            pnlTotalProjects.Name = "pnlTotalProjects";
            pnlTotalProjects.Size = new Size(252, 125);
            pnlTotalProjects.TabIndex = 3;
            // 
            // lblAvaliablePRojectsText
            // 
            lblAvaliablePRojectsText.AutoSize = true;
            lblAvaliablePRojectsText.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvaliablePRojectsText.ForeColor = Color.Navy;
            lblAvaliablePRojectsText.Location = new Point(3, 69);
            lblAvaliablePRojectsText.Name = "lblAvaliablePRojectsText";
            lblAvaliablePRojectsText.Size = new Size(241, 35);
            lblAvaliablePRojectsText.TabIndex = 1;
            lblAvaliablePRojectsText.Text = "Avaliable Projects";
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
            // FreelancerDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1258, 727);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Name = "FreelancerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FreelancerDashboard";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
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

        private Panel pnlHeader;
        private Label lblWelcome;
        private Label lblAppName;
        private Panel pnlSidebar;
        private Button btnLogout;
        private Button btnProfile;
       
        private Button btnCompletedProjects;
        private Button btnOngoingProjects;
        private Button btnMyProposals;
        private Button btnAvailableProjects;
        private Button btnDashboard;
        private Label lblClientTitle;
        private Panel pnlMainContent;
        private Label lblRecentProjects;
        private DataGridView dgvRecentProjects;
        private Panel pnlCompletedProjects;
        private Label lblOngoingProjectsText;
        private Label lblCompletedCount;
        private Panel pnlOngoingProjects;
        private Label lblPendingProposalsText;
        private Label lblOngoingCount;
        private Panel pnlTotalProjects;
        private Label lblAvaliablePRojectsText;
        private Label lblTotalProjectsCount;
        private Label lblDashboardSubtitle;
        private Label lblDashboardTitle;
        private Button btnPortfolio;
        private Button btnReview;
    }
}