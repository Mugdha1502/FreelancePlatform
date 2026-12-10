namespace FreelancePlatform.Forms
{
    partial class ClientOngoingProjectForm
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientOngoingProjectForm));
            pnlOngoingProjects = new Panel();
            btnBack = new Button();
            btnViewDetails = new Button();
            dgvOngoingProjects = new DataGridView();
            colAssignmentId = new DataGridViewTextBoxColumn();
            colProjectId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colFreelancer = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colAssignedDate = new DataGridViewTextBoxColumn();
            colStartDate = new DataGridViewTextBoxColumn();
            colDeadline = new DataGridViewTextBoxColumn();
            colProgress = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlOngoingProjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOngoingProjects).BeginInit();
            SuspendLayout();
            // 
            // pnlOngoingProjects
            // 
            pnlOngoingProjects.BackColor = Color.Transparent;
            pnlOngoingProjects.Controls.Add(btnBack);
            pnlOngoingProjects.Controls.Add(btnViewDetails);
            pnlOngoingProjects.Controls.Add(dgvOngoingProjects);
            pnlOngoingProjects.Controls.Add(lblSubtitle);
            pnlOngoingProjects.Controls.Add(lblTitle);
            pnlOngoingProjects.Location = new Point(69, 12);
            pnlOngoingProjects.Name = "pnlOngoingProjects";
            pnlOngoingProjects.Size = new Size(1208, 671);
            pnlOngoingProjects.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(755, 529);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 52);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.DarkSlateBlue;
            btnViewDetails.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(385, 529);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(149, 57);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click_1;
            // 
            // dgvOngoingProjects
            // 
            dgvOngoingProjects.AllowUserToAddRows = false;
            dgvOngoingProjects.AllowUserToDeleteRows = false;
            dgvOngoingProjects.AllowUserToResizeRows = false;
            dgvOngoingProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOngoingProjects.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOngoingProjects.BackgroundColor = Color.Lavender;
            dgvOngoingProjects.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvOngoingProjects.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvOngoingProjects.ColumnHeadersHeight = 75;
            dgvOngoingProjects.Columns.AddRange(new DataGridViewColumn[] { colAssignmentId, colProjectId, colTitle, colFreelancer, colAmount, colAssignedDate, colStartDate, colDeadline, colProgress, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SlateBlue;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvOngoingProjects.DefaultCellStyle = dataGridViewCellStyle2;
            dgvOngoingProjects.Location = new Point(21, 136);
            dgvOngoingProjects.MultiSelect = false;
            dgvOngoingProjects.Name = "dgvOngoingProjects";
            dgvOngoingProjects.ReadOnly = true;
            dgvOngoingProjects.RowHeadersVisible = false;
            dgvOngoingProjects.RowHeadersWidth = 51;
            dgvOngoingProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOngoingProjects.Size = new Size(1169, 370);
            dgvOngoingProjects.TabIndex = 2;
            // 
            // colAssignmentId
            // 
            colAssignmentId.HeaderText = "Assignment ID";
            colAssignmentId.MinimumWidth = 6;
            colAssignmentId.Name = "colAssignmentId";
            colAssignmentId.ReadOnly = true;
            colAssignmentId.Visible = false;
            // 
            // colProjectId
            // 
            colProjectId.HeaderText = "Project ID";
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
            // colFreelancer
            // 
            colFreelancer.HeaderText = "Freelancer";
            colFreelancer.MinimumWidth = 6;
            colFreelancer.Name = "colFreelancer";
            colFreelancer.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Agreed Amount";
            colAmount.MinimumWidth = 6;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // colAssignedDate
            // 
            colAssignedDate.HeaderText = "Assigned Date";
            colAssignedDate.MinimumWidth = 6;
            colAssignedDate.Name = "colAssignedDate";
            colAssignedDate.ReadOnly = true;
            // 
            // colStartDate
            // 
            colStartDate.HeaderText = "Start Date";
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
            // colProgress
            // 
            colProgress.HeaderText = "Progress";
            colProgress.MinimumWidth = 6;
            colProgress.Name = "colProgress";
            colProgress.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(287, 62);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(470, 35);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and manage your active projects";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(364, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(349, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Ongoing Projects ";
            // 
            // ClientOngoingProjectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1289, 722);
            Controls.Add(pnlOngoingProjects);
            Name = "ClientOngoingProjectForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientOngoingProjectForm";
            WindowState = FormWindowState.Maximized;
            pnlOngoingProjects.ResumeLayout(false);
            pnlOngoingProjects.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOngoingProjects).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlOngoingProjects;
        private Label lblSubtitle;
        private Label lblTitle;
        private DataGridView dgvOngoingProjects;
        private Button btnBack;
        private Button btnViewDetails;
        private DataGridViewTextBoxColumn colAssignmentId;
        private DataGridViewTextBoxColumn colProjectId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colFreelancer;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colAssignedDate;
        private DataGridViewTextBoxColumn colStartDate;
        private DataGridViewTextBoxColumn colDeadline;
        private DataGridViewTextBoxColumn colProgress;
        private DataGridViewTextBoxColumn colStatus;
    }
}