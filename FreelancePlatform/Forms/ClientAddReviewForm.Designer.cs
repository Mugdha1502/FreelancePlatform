namespace FreelancePlatform.Forms
{
    partial class ClientAddReviewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientAddReviewForm));
            pnlClientAddReview = new Panel();
            lblTitle = new Label();
            txtProject = new TextBox();
            txtFreelancer = new TextBox();
            cmbRating = new ComboBox();
            txtComment = new TextBox();
            btnSubmitReview = new TextBox();
            txtBack = new TextBox();
            pnlClientAddReview.SuspendLayout();
            SuspendLayout();
            // 
            // pnlClientAddReview
            // 
            pnlClientAddReview.BackColor = Color.Transparent;
            pnlClientAddReview.Controls.Add(txtBack);
            pnlClientAddReview.Controls.Add(btnSubmitReview);
            pnlClientAddReview.Controls.Add(txtComment);
            pnlClientAddReview.Controls.Add(cmbRating);
            pnlClientAddReview.Controls.Add(txtFreelancer);
            pnlClientAddReview.Controls.Add(txtProject);
            pnlClientAddReview.Controls.Add(lblTitle);
            pnlClientAddReview.Location = new Point(61, 12);
            pnlClientAddReview.Name = "pnlClientAddReview";
            pnlClientAddReview.Size = new Size(1054, 671);
            pnlClientAddReview.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(390, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(236, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Review";
            // 
            // txtProject
            // 
            txtProject.BackColor = Color.DarkSlateBlue;
            txtProject.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtProject.ForeColor = Color.White;
            txtProject.Location = new Point(177, 119);
            txtProject.Name = "txtProject";
            txtProject.Size = new Size(693, 39);
            txtProject.TabIndex = 1;
            // 
            // txtFreelancer
            // 
            txtFreelancer.BackColor = Color.DarkSlateBlue;
            txtFreelancer.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtFreelancer.ForeColor = Color.White;
            txtFreelancer.Location = new Point(177, 198);
            txtFreelancer.Name = "txtFreelancer";
            txtFreelancer.Size = new Size(693, 39);
            txtFreelancer.TabIndex = 2;
            // 
            // cmbRating
            // 
            cmbRating.BackColor = Color.DarkSlateBlue;
            cmbRating.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            cmbRating.ForeColor = Color.White;
            cmbRating.FormattingEnabled = true;
            cmbRating.Location = new Point(177, 274);
            cmbRating.Name = "cmbRating";
            cmbRating.Size = new Size(693, 39);
            cmbRating.TabIndex = 3;
            // 
            // txtComment
            // 
            txtComment.BackColor = Color.DarkSlateBlue;
            txtComment.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtComment.ForeColor = Color.White;
            txtComment.Location = new Point(177, 352);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(693, 125);
            txtComment.TabIndex = 4;
            // 
            // btnSubmitReview
            // 
            btnSubmitReview.BackColor = Color.DarkSlateBlue;
            btnSubmitReview.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnSubmitReview.ForeColor = Color.White;
            btnSubmitReview.Location = new Point(292, 522);
            btnSubmitReview.Name = "btnSubmitReview";
            btnSubmitReview.Size = new Size(197, 39);
            btnSubmitReview.TabIndex = 5;
            btnSubmitReview.Text = "Submit Review";
            // 
            // txtBack
            // 
            txtBack.BackColor = Color.DarkSlateBlue;
            txtBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtBack.ForeColor = Color.White;
            txtBack.Location = new Point(564, 522);
            txtBack.Name = "txtBack";
            txtBack.Size = new Size(90, 39);
            txtBack.TabIndex = 6;
            txtBack.Text = " Back";
            // 
            // ClientAddReviewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1206, 706);
            Controls.Add(pnlClientAddReview);
            Name = "ClientAddReviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientAddReviewForm";
            WindowState = FormWindowState.Maximized;
            pnlClientAddReview.ResumeLayout(false);
            pnlClientAddReview.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlClientAddReview;
        private TextBox txtFreelancer;
        private TextBox txtProject;
        private Label lblTitle;
        private TextBox txtBack;
        private TextBox btnSubmitReview;
        private TextBox txtComment;
        private ComboBox cmbRating;
    }
}