namespace FreelancePlatform.Forms
{
    partial class OngoingProjectsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OngoingProjectsForm));
            panel1 = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            dgvOngoingProjects = new DataGridView();
            colTitle = new DataGridViewTextBoxColumn();
            colClient = new DataGridViewTextBoxColumn();
            colBudget = new DataGridViewTextBoxColumn();
            colStartDate = new DataGridViewTextBoxColumn();
            colDeadline = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colProjectId = new DataGridViewTextBoxColumn();
            btnViewDetails = new Button();
            btnBack = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOngoingProjects).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnViewDetails);
            panel1.Controls.Add(dgvOngoingProjects);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(46, 32);
            panel1.Name = "panel1";
            panel1.Size = new Size(1154, 648);
            panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(419, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(338, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Ongoing Projects";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(373, 69);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(439, 33);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and manage your active projects";
            // 
            // dgvOngoingProjects
            // 
            dgvOngoingProjects.AllowUserToAddRows = false;
            dgvOngoingProjects.AllowUserToDeleteRows = false;
            dgvOngoingProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOngoingProjects.BackgroundColor = Color.Lavender;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvOngoingProjects.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvOngoingProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOngoingProjects.Columns.AddRange(new DataGridViewColumn[] { colTitle, colClient, colBudget, colStartDate, colDeadline, colStatus, colProjectId });
            dgvOngoingProjects.Location = new Point(60, 143);
            dgvOngoingProjects.MultiSelect = false;
            dgvOngoingProjects.Name = "dgvOngoingProjects";
            dgvOngoingProjects.ReadOnly = true;
            dgvOngoingProjects.RowHeadersWidth = 51;
            dgvOngoingProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOngoingProjects.Size = new Size(1042, 336);
            dgvOngoingProjects.TabIndex = 2;
            // 
            // colTitle
            // 
            colTitle.HeaderText = "Project Title";
            colTitle.MinimumWidth = 6;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colClient
            // 
            colClient.HeaderText = "Client";
            colClient.MinimumWidth = 6;
            colClient.Name = "colClient";
            colClient.ReadOnly = true;
            // 
            // colBudget
            // 
            colBudget.HeaderText = "Budget";
            colBudget.MinimumWidth = 6;
            colBudget.Name = "colBudget";
            colBudget.ReadOnly = true;
            // 
            // colStartDate
            // 
            colStartDate.HeaderText = "StartDate";
            colStartDate.MinimumWidth = 6;
            colStartDate.Name = "colStartDate";
            colStartDate.ReadOnly = true;
            // 
            // colDeadline
            // 
            colDeadline.HeaderText = "Deadline";
            colDeadline.MinimumWidth = 6;
            colDeadline.Name = "colDeadline";
            colDeadline.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colProjectId
            // 
            colProjectId.HeaderText = "ProjectId";
            colProjectId.MinimumWidth = 6;
            colProjectId.Name = "colProjectId";
            colProjectId.ReadOnly = true;
            colProjectId.Visible = false;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.DarkSlateBlue;
            btnViewDetails.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(300, 506);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(190, 46);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(621, 510);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(126, 42);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // OngoingProjectsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1212, 745);
            Controls.Add(panel1);
            Name = "OngoingProjectsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OngoingProjectsForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOngoingProjects).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblSubtitle;
        private Label lblTitle;
        private DataGridView dgvOngoingProjects;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colClient;
        private DataGridViewTextBoxColumn colBudget;
        private DataGridViewTextBoxColumn colStartDate;
        private DataGridViewTextBoxColumn colDeadline;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colProjectId;
        private Button btnBack;
        private Button btnViewDetails;
    }
}