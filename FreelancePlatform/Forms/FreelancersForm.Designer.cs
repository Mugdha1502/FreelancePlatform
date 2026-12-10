namespace FreelancePlatform.Forms
{
    partial class FreelancersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancersForm));
            panel1 = new Panel();
            btnBack = new Button();
            btnViewProfile = new Button();
            dgvFreelancers = new DataGridView();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFreelancers).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnViewProfile);
            panel1.Controls.Add(dgvFreelancers);
            panel1.Controls.Add(btnShowAll);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(lblSearch);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(160, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(1059, 656);
            panel1.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(662, 526);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(172, 56);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnViewProfile
            // 
            btnViewProfile.BackColor = Color.DarkSlateBlue;
            btnViewProfile.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            btnViewProfile.ForeColor = Color.White;
            btnViewProfile.Location = new Point(351, 527);
            btnViewProfile.Name = "btnViewProfile";
            btnViewProfile.Size = new Size(203, 55);
            btnViewProfile.TabIndex = 7;
            btnViewProfile.Text = "View Profile";
            btnViewProfile.UseVisualStyleBackColor = false;
            btnViewProfile.Click += btnViewProfile_Click;
            // 
            // dgvFreelancers
            // 
            dgvFreelancers.AllowUserToAddRows = false;
            dgvFreelancers.AllowUserToDeleteRows = false;
            dgvFreelancers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFreelancers.BackgroundColor = Color.Lavender;
            dgvFreelancers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFreelancers.Location = new Point(67, 228);
            dgvFreelancers.MultiSelect = false;
            dgvFreelancers.Name = "dgvFreelancers";
            dgvFreelancers.ReadOnly = true;
            dgvFreelancers.RowHeadersVisible = false;
            dgvFreelancers.RowHeadersWidth = 51;
            dgvFreelancers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFreelancers.Size = new Size(965, 273);
            dgvFreelancers.TabIndex = 6;
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = Color.DarkSlateBlue;
            btnShowAll.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            btnShowAll.ForeColor = Color.White;
            btnShowAll.Location = new Point(873, 142);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(159, 42);
            btnShowAll.TabIndex = 5;
            btnShowAll.Text = "show all";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkSlateBlue;
            btnSearch.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(747, 139);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 45);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.DarkSlateBlue;
            txtSearch.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(372, 139);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(433, 45);
            txtSearch.TabIndex = 3;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.Navy;
            lblSearch.Location = new Point(67, 142);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(299, 38);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search Freelancer :";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(340, 86);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(338, 33);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Browse available freelancers\n";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(351, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(338, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Find Freelancers";
            // 
            // FreelancersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1288, 692);
            Controls.Add(panel1);
            Name = "FreelancersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FreelancersForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFreelancers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label lblSearch;
        private Label lblSubtitle;
        private Label lblTitle;
        private Button btnBack;
        private Button btnViewProfile;
        private DataGridView dgvFreelancers;
        private Button btnShowAll;
    }
}