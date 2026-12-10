namespace FreelancePlatform.Forms
{
    partial class FreelancerCompletedProjectsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancerCompletedProjectsForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlFreelancerCompleted = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            dgvCompletedProjects = new DataGridView();
            colAssignmentId = new DataGridViewTextBoxColumn();
            colProjectId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colClient = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colStartDate = new DataGridViewTextBoxColumn();
            colCompletionDate = new DataGridViewTextBoxColumn();
            btnViewDetails = new Button();
            btnBack = new Button();
            pnlFreelancerCompleted.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompletedProjects).BeginInit();
            SuspendLayout();
            // 
            // pnlFreelancerCompleted
            // 
            pnlFreelancerCompleted.BackColor = Color.Transparent;
            pnlFreelancerCompleted.BackgroundImage = (Image)resources.GetObject("pnlFreelancerCompleted.BackgroundImage");
            pnlFreelancerCompleted.BackgroundImageLayout = ImageLayout.Stretch;
            pnlFreelancerCompleted.Controls.Add(lblTitle);
            pnlFreelancerCompleted.Controls.Add(lblSubtitle);
            pnlFreelancerCompleted.Controls.Add(dgvCompletedProjects);
            pnlFreelancerCompleted.Controls.Add(btnViewDetails);
            pnlFreelancerCompleted.Controls.Add(btnBack);
            pnlFreelancerCompleted.Location = new Point(0, 0);
            pnlFreelancerCompleted.Name = "pnlFreelancerCompleted";
            pnlFreelancerCompleted.Size = new Size(1280, 760);
            pnlFreelancerCompleted.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblTitle.Location = new Point(482, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(423, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Completed Projects";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Georgia", 14F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblSubtitle.Location = new Point(440, 76);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(463, 29);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View your successfully completed projects";
            // 
            // dgvCompletedProjects
            // 
            dgvCompletedProjects.AllowUserToAddRows = false;
            dgvCompletedProjects.AllowUserToDeleteRows = false;
            dgvCompletedProjects.AllowUserToResizeRows = false;
            dgvCompletedProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCompletedProjects.BackgroundColor = Color.FromArgb(244, 241, 255);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(72, 61, 139);
            dataGridViewCellStyle1.Font = new Font("Georgia", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(72, 61, 139);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCompletedProjects.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCompletedProjects.ColumnHeadersHeight = 44;
            dgvCompletedProjects.Columns.AddRange(new DataGridViewColumn[] { colAssignmentId, colProjectId, colTitle, colClient, colAmount, colStartDate, colCompletionDate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(238, 235, 251);
            dataGridViewCellStyle2.Font = new Font("Georgia", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 27, 75);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(106, 90, 205);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCompletedProjects.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCompletedProjects.EnableHeadersVisualStyles = false;
            dgvCompletedProjects.Location = new Point(50, 136);
            dgvCompletedProjects.MultiSelect = false;
            dgvCompletedProjects.Name = "dgvCompletedProjects";
            dgvCompletedProjects.ReadOnly = true;
            dgvCompletedProjects.RowHeadersVisible = false;
            dgvCompletedProjects.RowHeadersWidth = 51;
            dgvCompletedProjects.RowTemplate.Height = 32;
            dgvCompletedProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCompletedProjects.Size = new Size(1180, 500);
            dgvCompletedProjects.TabIndex = 2;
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
            colTitle.FillWeight = 180F;
            colTitle.HeaderText = "Project";
            colTitle.MinimumWidth = 160;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colClient
            // 
            colClient.FillWeight = 130F;
            colClient.HeaderText = "Client";
            colClient.MinimumWidth = 130;
            colClient.Name = "colClient";
            colClient.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Agreed Amount";
            colAmount.MinimumWidth = 115;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // colStartDate
            // 
            colStartDate.HeaderText = "Start Date";
            colStartDate.MinimumWidth = 115;
            colStartDate.Name = "colStartDate";
            colStartDate.ReadOnly = true;
            // 
            // colCompletionDate
            // 
            colCompletionDate.FillWeight = 110F;
            colCompletionDate.HeaderText = "Completion Date";
            colCompletionDate.MinimumWidth = 115;
            colCompletionDate.Name = "colCompletionDate";
            colCompletionDate.ReadOnly = true;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.FromArgb(72, 61, 139);
            btnViewDetails.Cursor = Cursors.Hand;
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Georgia", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(490, 664);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(160, 44);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(106, 90, 205);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Georgia", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(670, 664);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 44);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // FreelancerCompletedProjectsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlFreelancerCompleted);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FreelancerCompletedProjectsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Completed Projects";
            pnlFreelancerCompleted.ResumeLayout(false);
            pnlFreelancerCompleted.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompletedProjects).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFreelancerCompleted;
        private Label lblTitle;
        private Label lblSubtitle;
        private DataGridView dgvCompletedProjects;
        private DataGridViewTextBoxColumn colAssignmentId;
        private DataGridViewTextBoxColumn colProjectId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colClient;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colStartDate;
        private DataGridViewTextBoxColumn colCompletionDate;
        private Button btnViewDetails;
        private Button btnBack;
    }
}
