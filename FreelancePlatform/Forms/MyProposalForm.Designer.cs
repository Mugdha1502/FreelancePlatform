namespace FreelancePlatform.Forms
{
    partial class MyProposalForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyProposalForm));
            panel1 = new Panel();
            btnBack = new Button();
            btnViewDetails = new Button();
            dgvProposals = new DataGridView();
            colTitle = new DataGridViewTextBoxColumn();
            colProposedAmount = new DataGridViewTextBoxColumn();
            colEstimatedCompletionDate = new DataGridViewTextBoxColumn();
            colSubmissionDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colProposalId = new DataGridViewTextBoxColumn();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProposals).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnViewDetails);
            panel1.Controls.Add(dgvProposals);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            panel1.ForeColor = Color.Navy;
            panel1.Location = new Point(85, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(1157, 704);
            panel1.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(734, 545);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 44);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.DarkSlateBlue;
            btnViewDetails.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(379, 545);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(177, 49);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // dgvProposals
            // 
            dgvProposals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProposals.BackgroundColor = Color.Lavender;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProposals.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProposals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProposals.Columns.AddRange(new DataGridViewColumn[] { colTitle, colProposedAmount, colEstimatedCompletionDate, colSubmissionDate, colStatus, colProposalId });
            dgvProposals.Location = new Point(20, 165);
            dgvProposals.MultiSelect = false;
            dgvProposals.Name = "dgvProposals";
            dgvProposals.ReadOnly = true;
            dgvProposals.RowHeadersWidth = 51;
            dgvProposals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProposals.Size = new Size(1121, 349);
            dgvProposals.TabIndex = 2;
            // 
            // colTitle
            // 
            colTitle.HeaderText = "Title";
            colTitle.MinimumWidth = 6;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colProposedAmount
            // 
            colProposedAmount.HeaderText = "ProposedAmount";
            colProposedAmount.MinimumWidth = 6;
            colProposedAmount.Name = "colProposedAmount";
            colProposedAmount.ReadOnly = true;
            // 
            // colEstimatedCompletionDate
            // 
            colEstimatedCompletionDate.HeaderText = "Estimated Completion Date";
            colEstimatedCompletionDate.MinimumWidth = 6;
            colEstimatedCompletionDate.Name = "colEstimatedCompletionDate";
            colEstimatedCompletionDate.ReadOnly = true;
            // 
            // colSubmissionDate
            // 
            colSubmissionDate.HeaderText = "Submission Date";
            colSubmissionDate.MinimumWidth = 6;
            colSubmissionDate.Name = "colSubmissionDate";
            colSubmissionDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colProposalId
            // 
            colProposalId.HeaderText = "ProposalId";
            colProposalId.MinimumWidth = 6;
            colProposalId.Name = "colProposalId";
            colProposalId.ReadOnly = true;
            colProposalId.Visible = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(320, 74);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(473, 33);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and track your submitted proposals";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(430, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(270, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Proposals";
            // 
            // MyProposalForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1296, 737);
            Controls.Add(panel1);
            Name = "MyProposalForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MyProposalForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProposals).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dgvProposals;
        private Label lblSubtitle;
        private Label lblTitle;
        private Button btnBack;
        private Button btnViewDetails;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colProposedAmount;
        private DataGridViewTextBoxColumn colEstimatedCompletionDate;
        private DataGridViewTextBoxColumn colSubmissionDate;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colProposalId;
    }
}