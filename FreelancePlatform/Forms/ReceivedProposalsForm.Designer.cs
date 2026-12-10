namespace FreelancePlatform.Forms
{
    partial class ReceivedProposalsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 =
                new DataGridViewCellStyle();

            DataGridViewCellStyle dataGridViewCellStyle2 =
                new DataGridViewCellStyle();

            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(
                    typeof(ReceivedProposalsForm)
                );

            panel1 = new Panel();

            btnBack = new Button();
            btnReject = new Button();
            btnAccept = new Button();
            btnViewProposalDetails = new Button();

            dgvProposals = new DataGridView();

            colProject = new DataGridViewTextBoxColumn();
            colFreelancer = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colCompletion = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();

            colProposalId =
                new DataGridViewTextBoxColumn();

            colProjectId =
                new DataGridViewTextBoxColumn();

            colFreelancerId =
                new DataGridViewTextBoxColumn();

            cmbProjects = new ComboBox();

            lblProject = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();

            panel1.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                dgvProposals).BeginInit();

            SuspendLayout();


            // ============================================
            // PANEL
            // ============================================

            panel1.BackColor = Color.Transparent;

            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnReject);
            panel1.Controls.Add(btnAccept);
            panel1.Controls.Add(btnViewProposalDetails);

            panel1.Controls.Add(dgvProposals);

            panel1.Controls.Add(cmbProjects);

            panel1.Controls.Add(lblProject);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);

            panel1.Location =
                new Point(52, 31);

            panel1.Name =
                "panel1";

            panel1.Size =
                new Size(1236, 607);

            panel1.TabIndex = 0;


            // ============================================
            // BACK BUTTON
            // ============================================

            btnBack.BackColor =
                Color.DarkSlateBlue;

            btnBack.Font =
                new Font(
                    "Times New Roman",
                    16.2F,
                    FontStyle.Bold
                );

            btnBack.ForeColor =
                Color.White;

            btnBack.Location =
                new Point(908, 476);

            btnBack.Name =
                "btnBack";

            btnBack.Size =
                new Size(130, 54);

            btnBack.TabIndex = 8;

            btnBack.Text =
                "Back";

            btnBack.UseVisualStyleBackColor =
                false;

            btnBack.Click +=
                btnBack_Click;


            // ============================================
            // REJECT BUTTON
            // ============================================

            btnReject.BackColor =
                Color.DarkSlateBlue;

            btnReject.Font =
                new Font(
                    "Times New Roman",
                    16.2F,
                    FontStyle.Bold
                );

            btnReject.ForeColor =
                Color.White;

            btnReject.Location =
                new Point(720, 476);

            btnReject.Name =
                "btnReject";

            btnReject.Size =
                new Size(150, 54);

            btnReject.TabIndex = 7;

            btnReject.Text =
                "Reject";

            btnReject.UseVisualStyleBackColor =
                false;

            btnReject.Click +=
                btnReject_Click;


            // ============================================
            // ACCEPT BUTTON
            // ============================================

            btnAccept.BackColor =
                Color.DarkSlateBlue;

            btnAccept.Font =
                new Font(
                    "Times New Roman",
                    16.2F,
                    FontStyle.Bold
                );

            btnAccept.ForeColor =
                Color.White;

            btnAccept.Location =
                new Point(520, 476);

            btnAccept.Name =
                "btnAccept";

            btnAccept.Size =
                new Size(150, 54);

            btnAccept.TabIndex = 6;

            btnAccept.Text =
                "Accept";

            btnAccept.UseVisualStyleBackColor =
                false;

            btnAccept.Click +=
                btnAccept_Click;


            // ============================================
            // VIEW PROPOSAL DETAILS BUTTON
            // ============================================

            btnViewProposalDetails.BackColor =
                Color.DarkSlateBlue;

            btnViewProposalDetails.Font =
                new Font(
                    "Times New Roman",
                    16.2F,
                    FontStyle.Bold
                );

            btnViewProposalDetails.ForeColor =
                Color.White;

            btnViewProposalDetails.Location =
                new Point(145, 476);

            btnViewProposalDetails.Name =
                "btnViewProposalDetails";

            btnViewProposalDetails.Size =
                new Size(320, 54);

            btnViewProposalDetails.TabIndex = 5;

            btnViewProposalDetails.Text =
                "View Proposal Details";

            btnViewProposalDetails.UseVisualStyleBackColor =
                false;

            btnViewProposalDetails.Click +=
                btnViewProposalDetails_Click;


            // ============================================
            // DATAGRIDVIEW
            // ============================================

            dgvProposals.AllowUserToAddRows =
                false;

            dgvProposals.AllowUserToDeleteRows =
                false;

            dgvProposals.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProposals.BackgroundColor =
                Color.Lavender;

            dgvProposals.BorderStyle =
                BorderStyle.FixedSingle;


            // Header style
            dataGridViewCellStyle1.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridViewCellStyle1.BackColor =
                Color.DarkSlateBlue;

            dataGridViewCellStyle1.Font =
                new Font(
                    "Times New Roman",
                    16.2F,
                    FontStyle.Bold
                );

            dataGridViewCellStyle1.ForeColor =
                Color.White;

            dataGridViewCellStyle1.SelectionBackColor =
                Color.DarkSlateBlue;

            dataGridViewCellStyle1.SelectionForeColor =
                Color.White;

            dataGridViewCellStyle1.WrapMode =
                DataGridViewTriState.True;

            dgvProposals.ColumnHeadersDefaultCellStyle =
                dataGridViewCellStyle1;

            dgvProposals.ColumnHeadersHeight =
                45;

            dgvProposals.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;


            // Row style
            dataGridViewCellStyle2.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridViewCellStyle2.Font =
                new Font(
                    "Times New Roman",
                    13.8F,
                    FontStyle.Regular
                );

            dataGridViewCellStyle2.SelectionBackColor =
                Color.MediumPurple;

            dataGridViewCellStyle2.SelectionForeColor =
                Color.White;

            dgvProposals.DefaultCellStyle =
                dataGridViewCellStyle2;


            dgvProposals.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    colProject,
                    colFreelancer,
                    colAmount,
                    colCompletion,
                    colStatus,
                    colProposalId,
                    colProjectId,
                    colFreelancerId
                }
            );

            dgvProposals.Location =
                new Point(120, 202);

            dgvProposals.Name =
                "dgvProposals";

            dgvProposals.ReadOnly =
                true;

            dgvProposals.RowHeadersVisible =
                false;

            dgvProposals.RowHeadersWidth =
                51;

            dgvProposals.RowTemplate.Height =
                40;

            dgvProposals.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProposals.MultiSelect =
                false;

            dgvProposals.Size =
                new Size(950, 252);

            dgvProposals.TabIndex = 4;

            dgvProposals.CellClick +=
                dgvProposals_CellClick;


            // ============================================
            // PROJECT COLUMN
            // ============================================

            colProject.HeaderText =
                "Project";

            colProject.MinimumWidth =
                6;

            colProject.Name =
                "colProject";

            colProject.ReadOnly =
                true;


            // ============================================
            // FREELANCER COLUMN
            // ============================================

            colFreelancer.HeaderText =
                "Freelancer";

            colFreelancer.MinimumWidth =
                6;

            colFreelancer.Name =
                "colFreelancer";

            colFreelancer.ReadOnly =
                true;


            // ============================================
            // AMOUNT COLUMN
            // ============================================

            colAmount.HeaderText =
                "Amount";

            colAmount.MinimumWidth =
                6;

            colAmount.Name =
                "colAmount";

            colAmount.ReadOnly =
                true;


            // ============================================
            // COMPLETION COLUMN
            // ============================================

            colCompletion.HeaderText =
                "Completion";

            colCompletion.MinimumWidth =
                6;

            colCompletion.Name =
                "colCompletion";

            colCompletion.ReadOnly =
                true;


            // ============================================
            // STATUS COLUMN
            // ============================================

            colStatus.HeaderText =
                "Status";

            colStatus.MinimumWidth =
                6;

            colStatus.Name =
                "colStatus";

            colStatus.ReadOnly =
                true;


            // ============================================
            // HIDDEN PROPOSAL ID
            // ============================================

            colProposalId.HeaderText =
                "ProposalId";

            colProposalId.MinimumWidth =
                6;

            colProposalId.Name =
                "colProposalId";

            colProposalId.ReadOnly =
                true;

            colProposalId.Visible =
                false;


            // ============================================
            // HIDDEN PROJECT ID
            // ============================================

            colProjectId.HeaderText =
                "ProjectId";

            colProjectId.MinimumWidth =
                6;

            colProjectId.Name =
                "colProjectId";

            colProjectId.ReadOnly =
                true;

            colProjectId.Visible =
                false;


            // ============================================
            // HIDDEN FREELANCER ID
            // ============================================

            colFreelancerId.HeaderText =
                "FreelancerId";

            colFreelancerId.MinimumWidth =
                6;

            colFreelancerId.Name =
                "colFreelancerId";

            colFreelancerId.ReadOnly =
                true;

            colFreelancerId.Visible =
                false;


            // ============================================
            // PROJECT COMBOBOX
            // ============================================

            cmbProjects.BackColor =
                Color.DarkSlateBlue;

            cmbProjects.Font =
                new Font(
                    "Times New Roman",
                    18F,
                    FontStyle.Bold
                );

            cmbProjects.ForeColor =
                Color.White;

            cmbProjects.FormattingEnabled =
                true;

            cmbProjects.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbProjects.Location =
                new Point(304, 126);

            cmbProjects.Name =
                "cmbProjects";

            cmbProjects.Size =
                new Size(718, 43);

            cmbProjects.TabIndex = 3;

            cmbProjects.SelectedIndexChanged +=
                cmbProjects_SelectedIndexChanged;


            // ============================================
            // PROJECT LABEL
            // ============================================

            lblProject.AutoSize =
                true;

            lblProject.Font =
                new Font(
                    "Times New Roman",
                    19.8F,
                    FontStyle.Bold
                );

            lblProject.ForeColor =
                Color.Navy;

            lblProject.Location =
                new Point(136, 126);

            lblProject.Name =
                "lblProject";

            lblProject.Size =
                new Size(141, 38);

            lblProject.TabIndex = 2;

            lblProject.Text =
                "Project :";


            // ============================================
            // SUBTITLE
            // ============================================

            lblSubtitle.AutoSize =
                true;

            lblSubtitle.Font =
                new Font(
                    "Times New Roman",
                    18F,
                    FontStyle.Italic
                );

            lblSubtitle.ForeColor =
                Color.Navy;

            lblSubtitle.Location =
                new Point(443, 74);

            lblSubtitle.Name =
                "lblSubtitle";

            lblSubtitle.Size =
                new Size(354, 35);

            lblSubtitle.TabIndex = 1;

            lblSubtitle.Text =
                "Review freelancer proposals";


            // ============================================
            // TITLE
            // ============================================

            lblTitle.AutoSize =
                true;

            lblTitle.Font =
                new Font(
                    "Times New Roman",
                    25.8F,
                    FontStyle.Bold |
                    FontStyle.Italic
                );

            lblTitle.ForeColor =
                Color.Navy;

            lblTitle.Location =
                new Point(420, 14);

            lblTitle.Name =
                "lblTitle";

            lblTitle.Size =
                new Size(374, 51);

            lblTitle.TabIndex = 0;

            lblTitle.Text =
                "Received Proposals";


            // ============================================
            // RECEIVED PROPOSALS FORM
            // ============================================

            AutoScaleDimensions =
                new SizeF(8F, 20F);

            AutoScaleMode =
                AutoScaleMode.Font;

            BackgroundImage =
                (Image)resources.GetObject(
                    "$this.BackgroundImage"
                );

            BackgroundImageLayout =
                ImageLayout.Stretch;

            ClientSize =
                new Size(1363, 686);

            Controls.Add(panel1);

            Name =
                "ReceivedProposalsForm";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "Received Proposals";

            WindowState =
                FormWindowState.Maximized;

            Load +=
                ReceivedProposalsForm_Load;


            panel1.ResumeLayout(false);
            panel1.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                dgvProposals).EndInit();

            ResumeLayout(false);
        }

        #endregion


        private Panel panel1;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblProject;

        private ComboBox cmbProjects;

        private DataGridView dgvProposals;

        private DataGridViewTextBoxColumn colProject;
        private DataGridViewTextBoxColumn colFreelancer;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colCompletion;
        private DataGridViewTextBoxColumn colStatus;

        private DataGridViewTextBoxColumn colProposalId;
        private DataGridViewTextBoxColumn colProjectId;
        private DataGridViewTextBoxColumn colFreelancerId;

        private Button btnViewProposalDetails;
        private Button btnAccept;
        private Button btnReject;
        private Button btnBack;
    }
}