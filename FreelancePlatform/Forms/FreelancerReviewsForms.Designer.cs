namespace FreelancePlatform.Forms
{
    partial class FreelancerReviewsForms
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancerReviewsForms));
            pnlReviews = new Panel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            dgvReviews = new DataGridView();
            btnBack = new Button();
            colProject = new DataGridViewTextBoxColumn();
            colClient = new DataGridViewTextBoxColumn();
            colRating = new DataGridViewTextBoxColumn();
            colComment = new DataGridViewTextBoxColumn();
            colReviewDate = new DataGridViewTextBoxColumn();
            pnlReviews.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
            SuspendLayout();
            // 
            // pnlReviews
            // 
            pnlReviews.BackColor = Color.Transparent;
            pnlReviews.Controls.Add(btnBack);
            pnlReviews.Controls.Add(dgvReviews);
            pnlReviews.Controls.Add(lblSubTitle);
            pnlReviews.Controls.Add(lblTitle);
            pnlReviews.Location = new Point(129, 26);
            pnlReviews.Name = "pnlReviews";
            pnlReviews.Size = new Size(1004, 624);
            pnlReviews.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(384, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(239, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Reviews";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = Color.Navy;
            lblSubTitle.Location = new Point(330, 65);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(330, 33);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "View feedbacks from Clients";
            // 
            // dgvReviews
            // 
            dgvReviews.AllowUserToAddRows = false;
            dgvReviews.AllowUserToDeleteRows = false;
            dgvReviews.AllowUserToResizeRows = false;
            dgvReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReviews.BackgroundColor = Color.Lavender;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReviews.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReviews.Columns.AddRange(new DataGridViewColumn[] { colProject, colClient, colRating, colComment, colReviewDate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SlateBlue;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReviews.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReviews.EnableHeadersVisualStyles = false;
            dgvReviews.Location = new Point(42, 167);
            dgvReviews.MultiSelect = false;
            dgvReviews.Name = "dgvReviews";
            dgvReviews.ReadOnly = true;
            dgvReviews.RowHeadersVisible = false;
            dgvReviews.RowHeadersWidth = 51;
            dgvReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReviews.Size = new Size(921, 358);
            dgvReviews.TabIndex = 2;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(413, 531);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(84, 56);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back ";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // colProject
            // 
            colProject.HeaderText = "Project";
            colProject.MinimumWidth = 6;
            colProject.Name = "colProject";
            colProject.ReadOnly = true;
            // 
            // colClient
            // 
            colClient.HeaderText = "Client";
            colClient.MinimumWidth = 6;
            colClient.Name = "colClient";
            colClient.ReadOnly = true;
            // 
            // colRating
            // 
            colRating.HeaderText = "Rating";
            colRating.MinimumWidth = 6;
            colRating.Name = "colRating";
            colRating.ReadOnly = true;
            // 
            // colComment
            // 
            colComment.HeaderText = "Comment";
            colComment.MinimumWidth = 6;
            colComment.Name = "colComment";
            colComment.ReadOnly = true;
            // 
            // colReviewDate
            // 
            colReviewDate.HeaderText = "Review Date";
            colReviewDate.MinimumWidth = 6;
            colReviewDate.Name = "colReviewDate";
            colReviewDate.ReadOnly = true;
            // 
            // FreelancerReviewsForms
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1254, 714);
            Controls.Add(pnlReviews);
            Name = "FreelancerReviewsForms";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FreelancerReviewsForms";
            WindowState = FormWindowState.Maximized;
            pnlReviews.ResumeLayout(false);
            pnlReviews.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlReviews;
        private DataGridView dgvReviews;
        private Label lblSubTitle;
        private Label lblTitle;
        private Button btnBack;
        private DataGridViewTextBoxColumn colProject;
        private DataGridViewTextBoxColumn colClient;
        private DataGridViewTextBoxColumn colRating;
        private DataGridViewTextBoxColumn colComment;
        private DataGridViewTextBoxColumn colReviewDate;
    }
}