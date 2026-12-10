namespace FreelancePlatform.Forms
{
    partial class ClientCompletedProjectsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientCompletedProjectsForm));
            pnlClientCompletedProject = new Panel();
            lblTitle = new Label();
            label1 = new Label();
            dgvCompletedProjects = new DataGridView();
            colAssignedId = new DataGridViewTextBoxColumn();
            colProjectId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colFreelancer = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colStartDate = new DataGridViewTextBoxColumn();
            colCompletionDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btn = new Button();
            btnBack = new Button();
            pnlClientCompletedProject.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompletedProjects).BeginInit();
            SuspendLayout();
            // 
            // pnlClientCompletedProject
            // 
            pnlClientCompletedProject.BackColor = Color.Transparent;
            pnlClientCompletedProject.Controls.Add(btnBack);
            pnlClientCompletedProject.Controls.Add(btn);
            pnlClientCompletedProject.Controls.Add(dgvCompletedProjects);
            pnlClientCompletedProject.Controls.Add(label1);
            pnlClientCompletedProject.Controls.Add(lblTitle);
            pnlClientCompletedProject.Location = new Point(1, 23);
            pnlClientCompletedProject.Name = "pnlClientCompletedProject";
            pnlClientCompletedProject.Size = new Size(1193, 645);
            pnlClientCompletedProject.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(408, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(385, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Completed Projects ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(366, 69);
            label1.Name = "label1";
            label1.Size = new Size(483, 33);
            label1.TabIndex = 1;
            label1.Text = "View your successfully completed projects";
            // 
            // dgvCompletedProjects
            // 
            dgvCompletedProjects.AllowUserToAddRows = false;
            dgvCompletedProjects.AllowUserToDeleteRows = false;
            dgvCompletedProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCompletedProjects.BackgroundColor = Color.Lavender;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCompletedProjects.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCompletedProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCompletedProjects.Columns.AddRange(new DataGridViewColumn[] { colAssignedId, colProjectId, colTitle, colFreelancer, colAmount, colStartDate, colCompletionDate, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SlateBlue;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCompletedProjects.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCompletedProjects.Location = new Point(35, 133);
            dgvCompletedProjects.MultiSelect = false;
            dgvCompletedProjects.Name = "dgvCompletedProjects";
            dgvCompletedProjects.ReadOnly = true;
            dgvCompletedProjects.RowHeadersVisible = false;
            dgvCompletedProjects.RowHeadersWidth = 51;
            dgvCompletedProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCompletedProjects.Size = new Size(1137, 416);
            dgvCompletedProjects.TabIndex = 2;
            // 
            // colAssignedId
            // 
            colAssignedId.HeaderText = "Assigned ID";
            colAssignedId.MinimumWidth = 6;
            colAssignedId.Name = "colAssignedId";
            colAssignedId.ReadOnly = true;
            colAssignedId.Visible = false;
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
            colTitle.HeaderText = "Title";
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
            // colStartDate
            // 
            colStartDate.HeaderText = "Start Date";
            colStartDate.MinimumWidth = 6;
            colStartDate.Name = "colStartDate";
            colStartDate.ReadOnly = true;
            // 
            // colCompletionDate
            // 
            colCompletionDate.HeaderText = "CompletionDate";
            colCompletionDate.MinimumWidth = 6;
            colCompletionDate.Name = "colCompletionDate";
            colCompletionDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Staus";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btn
            // 
            btn.BackColor = Color.DarkSlateBlue;
            btn.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn.ForeColor = Color.White;
            btn.Location = new Point(330, 565);
            btn.Name = "btn";
            btn.Size = new Size(207, 61);
            btn.TabIndex = 3;
            btn.Text = "View Details";
            btn.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(672, 565);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(121, 61);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // ClientCompletedProjectsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1206, 712);
            Controls.Add(pnlClientCompletedProject);
            Name = "ClientCompletedProjectsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientCompletedProjectsForm";
            WindowState = FormWindowState.Maximized;
            pnlClientCompletedProject.ResumeLayout(false);
            pnlClientCompletedProject.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompletedProjects).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClientCompletedProject;
        private DataGridView dgvCompletedProjects;
        private Label label1;
        private Label lblTitle;
        private Button btnBack;
        private Button btn;
        private DataGridViewTextBoxColumn colAssignedId;
        private DataGridViewTextBoxColumn colProjectId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colFreelancer;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colStartDate;
        private DataGridViewTextBoxColumn colCompletionDate;
        private DataGridViewTextBoxColumn colStatus;
    }
}