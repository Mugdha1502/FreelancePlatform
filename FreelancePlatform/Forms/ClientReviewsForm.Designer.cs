namespace FreelancePlatform.Forms
{
    partial class ClientReviewsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientReviewsForm));
            pnlClientReview = new Panel();
            lblTitle = new Label();
            label1 = new Label();
            dgvReviews = new DataGridView();
            colAssignmentId = new DataGridViewTextBoxColumn();
            colFreelancerId = new DataGridViewTextBoxColumn();
            colProject = new DataGridViewTextBoxColumn();
            colFreelancer = new DataGridViewTextBoxColumn();
            colCompletionDate = new DataGridViewTextBoxColumn();
            colRating = new DataGridViewTextBoxColumn();
            colReviewStatus = new DataGridViewTextBoxColumn();
            btnAddReview = new Button();
            btnViewReview = new Button();
            btnBack = new Button();
            pnlClientReview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
            SuspendLayout();
            // 
            // pnlClientReview
            // 
            pnlClientReview.BackColor = Color.Transparent;
            pnlClientReview.Controls.Add(btnBack);
            pnlClientReview.Controls.Add(btnViewReview);
            pnlClientReview.Controls.Add(btnAddReview);
            pnlClientReview.Controls.Add(dgvReviews);
            pnlClientReview.Controls.Add(label1);
            pnlClientReview.Controls.Add(lblTitle);
            pnlClientReview.Location = new Point(76, 22);
            pnlClientReview.Name = "pnlClientReview";
            pnlClientReview.Size = new Size(1116, 694);
            pnlClientReview.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(447, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(169, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reviews";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(331, 65);
            label1.Name = "label1";
            label1.Size = new Size(437, 33);
            label1.TabIndex = 1;
            label1.Text = "Rate and review completed freelancer";
            // 
            // dgvReviews
            // 
            dgvReviews.AllowUserToAddRows = false;
            dgvReviews.AllowUserToDeleteRows = false;
            dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.BackgroundColor = Color.Lavender;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReviews.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReviews.Columns.AddRange(new DataGridViewColumn[] { colAssignmentId, colFreelancerId, colProject, colFreelancer, colCompletionDate, colRating, colReviewStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SlateBlue;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReviews.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReviews.Location = new Point(32, 168);
            dgvReviews.MultiSelect = false;
            dgvReviews.Name = "dgvReviews";
            dgvReviews.ReadOnly = true;
            dgvReviews.RowHeadersVisible = false;
            dgvReviews.RowHeadersWidth = 51;
            dgvReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReviews.Size = new Size(1051, 393);
            dgvReviews.TabIndex = 2;
            // 
            // colAssignmentId
            // 
            colAssignmentId.HeaderText = "Assignment ID";
            colAssignmentId.MinimumWidth = 6;
            colAssignmentId.Name = "colAssignmentId";
            colAssignmentId.ReadOnly = true;
            colAssignmentId.Visible = false;
            // 
            // colFreelancerId
            // 
            colFreelancerId.HeaderText = "Freelancer ID";
            colFreelancerId.MinimumWidth = 6;
            colFreelancerId.Name = "colFreelancerId";
            colFreelancerId.ReadOnly = true;
            colFreelancerId.Visible = false;
            // 
            // colProject
            // 
            colProject.HeaderText = "Project";
            colProject.MinimumWidth = 6;
            colProject.Name = "colProject";
            colProject.ReadOnly = true;
            // 
            // colFreelancer
            // 
            colFreelancer.HeaderText = "Freelancer";
            colFreelancer.MinimumWidth = 6;
            colFreelancer.Name = "colFreelancer";
            colFreelancer.ReadOnly = true;
            // 
            // colCompletionDate
            // 
            colCompletionDate.HeaderText = "Completion Date";
            colCompletionDate.MinimumWidth = 6;
            colCompletionDate.Name = "colCompletionDate";
            colCompletionDate.ReadOnly = true;
            // 
            // colRating
            // 
            colRating.HeaderText = "Rating";
            colRating.MinimumWidth = 6;
            colRating.Name = "colRating";
            colRating.ReadOnly = true;
            // 
            // colReviewStatus
            // 
            colReviewStatus.HeaderText = "Review Status";
            colReviewStatus.MinimumWidth = 6;
            colReviewStatus.Name = "colReviewStatus";
            colReviewStatus.ReadOnly = true;
            // 
            // btnAddReview
            // 
            btnAddReview.BackColor = Color.DarkSlateBlue;
            btnAddReview.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddReview.ForeColor = Color.White;
            btnAddReview.Location = new Point(153, 589);
            btnAddReview.Name = "btnAddReview";
            btnAddReview.Size = new Size(190, 54);
            btnAddReview.TabIndex = 3;
            btnAddReview.Text = "Add Review";
            btnAddReview.UseVisualStyleBackColor = false;
            // 
            // btnViewReview
            // 
            btnViewReview.BackColor = Color.DarkSlateBlue;
            btnViewReview.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnViewReview.ForeColor = Color.White;
            btnViewReview.Location = new Point(457, 589);
            btnViewReview.Name = "btnViewReview";
            btnViewReview.Size = new Size(204, 54);
            btnViewReview.TabIndex = 4;
            btnViewReview.Text = "View Review";
            btnViewReview.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(766, 589);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 54);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // ClientReviewsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1231, 744);
            Controls.Add(pnlClientReview);
            Name = "ClientReviewsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientReviewsForm";
            WindowState = FormWindowState.Maximized;
            pnlClientReview.ResumeLayout(false);
            pnlClientReview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClientReview;
        private Label lblTitle;
        private DataGridView dgvReviews;
        private DataGridViewTextBoxColumn colAssignmentId;
        private DataGridViewTextBoxColumn colFreelancerId;
        private DataGridViewTextBoxColumn colProject;
        private DataGridViewTextBoxColumn colFreelancer;
        private DataGridViewTextBoxColumn colCompletionDate;
        private DataGridViewTextBoxColumn colRating;
        private DataGridViewTextBoxColumn colReviewStatus;
        private Label label1;
        private Button btnBack;
        private Button btnViewReview;
        private Button btnAddReview;
    }
}