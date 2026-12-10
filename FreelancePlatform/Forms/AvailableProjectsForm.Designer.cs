namespace FreelancePlatform.Forms
{
    partial class AvailableProjectsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AvailableProjectsForm));
            panel1 = new Panel();
            cmbProjectFilter = new ComboBox();
            lblFilter = new Label();
            btnBack = new Button();
            btnViewDetails = new Button();
            dgvProjects = new DataGridView();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            colProjectId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colRequiredSkill = new DataGridViewTextBoxColumn();
            colSkillMatched = new DataGridViewTextBoxColumn();
            colBudget = new DataGridViewTextBoxColumn();
            colDeadline = new DataGridViewTextBoxColumn();
            colDatePosted = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjects).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(cmbProjectFilter);
            panel1.Controls.Add(lblFilter);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnViewDetails);
            panel1.Controls.Add(dgvProjects);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(lblSearch);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.ForeColor = Color.Navy;
            panel1.Location = new Point(122, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(1155, 668);
            panel1.TabIndex = 0;
            // 
            // cmbProjectFilter
            // 
            cmbProjectFilter.BackColor = Color.DarkSlateBlue;
            cmbProjectFilter.ForeColor = Color.White;
            cmbProjectFilter.FormattingEnabled = true;
            cmbProjectFilter.Location = new Point(327, 142);
            cmbProjectFilter.Name = "cmbProjectFilter";
            cmbProjectFilter.Size = new Size(359, 43);
            cmbProjectFilter.TabIndex = 10;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Times New Roman", 19F, FontStyle.Bold);
            lblFilter.Location = new Point(219, 142);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(102, 36);
            lblFilter.TabIndex = 9;
            lblFilter.Text = "View :";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(622, 592);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(115, 44);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.DarkSlateBlue;
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(342, 588);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(202, 48);
            btnViewDetails.TabIndex = 7;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // dgvProjects
            // 
            dgvProjects.AllowUserToAddRows = false;
            dgvProjects.AllowUserToDeleteRows = false;
            dgvProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProjects.BackgroundColor = Color.Lavender;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProjects.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProjects.Columns.AddRange(new DataGridViewColumn[] { colProjectId, colTitle, colDescription, colRequiredSkill, colSkillMatched, colBudget, colDeadline, colDatePosted });
            dgvProjects.Location = new Point(20, 291);
            dgvProjects.MultiSelect = false;
            dgvProjects.Name = "dgvProjects";
            dgvProjects.ReadOnly = true;
            dgvProjects.RowHeadersVisible = false;
            dgvProjects.RowHeadersWidth = 51;
            dgvProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProjects.Size = new Size(1113, 295);
            dgvProjects.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DarkSlateBlue;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(707, 219);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(155, 42);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.DarkSlateBlue;
            txtSearch.Location = new Point(327, 220);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(359, 42);
            txtSearch.TabIndex = 3;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.Navy;
            lblSearch.Location = new Point(72, 224);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(249, 38);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search Project :";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(316, 74);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(385, 33);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Browse projects posted by clients";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(342, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(348, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Available Projects";
            // 
            // colProjectId
            // 
            colProjectId.HeaderText = "ProjectId";
            colProjectId.MinimumWidth = 6;
            colProjectId.Name = "colProjectId";
            colProjectId.ReadOnly = true;
            colProjectId.Visible = false;
            // 
            // colTitle
            // 
            colTitle.HeaderText = "Project Title";
            colTitle.MinimumWidth = 6;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "Description";
            colDescription.MinimumWidth = 6;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // colRequiredSkill
            // 
            colRequiredSkill.HeaderText = "Required Skills";
            colRequiredSkill.MinimumWidth = 6;
            colRequiredSkill.Name = "colRequiredSkill";
            colRequiredSkill.ReadOnly = true;
            // 
            // colSkillMatched
            // 
            colSkillMatched.HeaderText = "Skills Matched";
            colSkillMatched.MinimumWidth = 6;
            colSkillMatched.Name = "colSkillMatched";
            colSkillMatched.ReadOnly = true;
            // 
            // colBudget
            // 
            colBudget.HeaderText = "Budget";
            colBudget.MinimumWidth = 6;
            colBudget.Name = "colBudget";
            colBudget.ReadOnly = true;
            // 
            // colDeadline
            // 
            colDeadline.HeaderText = "Deadline";
            colDeadline.MinimumWidth = 6;
            colDeadline.Name = "colDeadline";
            colDeadline.ReadOnly = true;
            // 
            // colDatePosted
            // 
            colDatePosted.HeaderText = "Date Posted";
            colDatePosted.MinimumWidth = 6;
            colDatePosted.Name = "colDatePosted";
            colDatePosted.ReadOnly = true;
            // 
            // AvailableProjectsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1313, 737);
            Controls.Add(panel1);
            Name = "AvailableProjectsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AvailableProjectsForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjects).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtSearch;
        private Label lblSearch;
        private Label lblSubtitle;
        private Label lblTitle;
        private DataGridView dgvProjects;
        private Button btnSearch;
        private Button btnBack;
        private Button btnViewDetails;
        private ComboBox cmbProjectFilter;
        private Label lblFilter;
        private DataGridViewTextBoxColumn colProjectId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colRequiredSkill;
        private DataGridViewTextBoxColumn colSkillMatched;
        private DataGridViewTextBoxColumn colBudget;
        private DataGridViewTextBoxColumn colDeadline;
        private DataGridViewTextBoxColumn colDatePosted;
    }
}