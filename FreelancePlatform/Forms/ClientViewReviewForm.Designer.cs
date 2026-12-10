namespace FreelancePlatform.Forms
{
    partial class ClientViewReviewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientViewReviewForm));
            panel1 = new Panel();
            lblTitle = new Label();
            txtProject = new TextBox();
            txtFreelancer = new TextBox();
            txtRating = new TextBox();
            txtComment = new TextBox();
            txtReviewDate = new TextBox();
            btnBack = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(txtReviewDate);
            panel1.Controls.Add(txtComment);
            panel1.Controls.Add(txtRating);
            panel1.Controls.Add(txtFreelancer);
            panel1.Controls.Add(txtProject);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(97, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1068, 693);
            panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(363, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(290, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Review Details";
            // 
            // txtProject
            // 
            txtProject.BackColor = Color.DarkSlateBlue;
            txtProject.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtProject.ForeColor = Color.White;
            txtProject.Location = new Point(155, 97);
            txtProject.Name = "txtProject";
            txtProject.ReadOnly = true;
            txtProject.Size = new Size(667, 39);
            txtProject.TabIndex = 1;
            // 
            // txtFreelancer
            // 
            txtFreelancer.BackColor = Color.DarkSlateBlue;
            txtFreelancer.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtFreelancer.ForeColor = Color.White;
            txtFreelancer.Location = new Point(155, 181);
            txtFreelancer.Name = "txtFreelancer";
            txtFreelancer.ReadOnly = true;
            txtFreelancer.Size = new Size(667, 39);
            txtFreelancer.TabIndex = 2;
            // 
            // txtRating
            // 
            txtRating.BackColor = Color.DarkSlateBlue;
            txtRating.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtRating.ForeColor = Color.White;
            txtRating.Location = new Point(155, 270);
            txtRating.Name = "txtRating";
            txtRating.ReadOnly = true;
            txtRating.Size = new Size(667, 39);
            txtRating.TabIndex = 3;
            // 
            // txtComment
            // 
            txtComment.BackColor = Color.DarkSlateBlue;
            txtComment.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtComment.ForeColor = Color.White;
            txtComment.Location = new Point(155, 360);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.ReadOnly = true;
            txtComment.Size = new Size(667, 108);
            txtComment.TabIndex = 4;
            // 
            // txtReviewDate
            // 
            txtReviewDate.BackColor = Color.DarkSlateBlue;
            txtReviewDate.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtReviewDate.ForeColor = Color.White;
            txtReviewDate.Location = new Point(155, 492);
            txtReviewDate.Name = "txtReviewDate";
            txtReviewDate.ReadOnly = true;
            txtReviewDate.Size = new Size(667, 39);
            txtReviewDate.TabIndex = 5;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(440, 568);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(108, 47);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // ClientViewReviewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1244, 746);
            Controls.Add(panel1);
            Name = "ClientViewReviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientViewReviewForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtReviewDate;
        private TextBox txtComment;
        private TextBox txtRating;
        private TextBox txtFreelancer;
        private TextBox txtProject;
        private Label lblTitle;
        private Button btnBack;
    }
}