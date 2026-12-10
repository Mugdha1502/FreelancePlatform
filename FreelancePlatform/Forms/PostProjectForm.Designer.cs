namespace FreelancePlatform.Forms
{
    partial class PostProjectForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PostProjectForm));
            pnlPostProject = new Panel();
            dtpDeadline = new CustomDateTimePicker();
            btnCancel = new Button();
            txtBudget = new TextBox();
            rtbDescription = new RichTextBox();
            txtProjectTitle = new TextBox();
            btnPostProject = new Button();
            lblDeadline = new Label();
            lblBudget = new Label();
            lblDescription = new Label();
            lblProjectTitle = new Label();
            lblSubtitle = new Label();
            lblHeading = new Label();
            lblRequiredSkills = new Label();
            clbSkills = new CheckedListBox();
            pnlPostProject.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPostProject
            // 
            pnlPostProject.BackgroundImage = (Image)resources.GetObject("pnlPostProject.BackgroundImage");
            pnlPostProject.BackgroundImageLayout = ImageLayout.Stretch;
            pnlPostProject.Controls.Add(clbSkills);
            pnlPostProject.Controls.Add(lblRequiredSkills);
            pnlPostProject.Controls.Add(dtpDeadline);
            pnlPostProject.Controls.Add(btnCancel);
            pnlPostProject.Controls.Add(txtBudget);
            pnlPostProject.Controls.Add(rtbDescription);
            pnlPostProject.Controls.Add(txtProjectTitle);
            pnlPostProject.Controls.Add(btnPostProject);
            pnlPostProject.Controls.Add(lblDeadline);
            pnlPostProject.Controls.Add(lblBudget);
            pnlPostProject.Controls.Add(lblDescription);
            pnlPostProject.Controls.Add(lblProjectTitle);
            pnlPostProject.Controls.Add(lblSubtitle);
            pnlPostProject.Controls.Add(lblHeading);
            pnlPostProject.Location = new Point(3, 2);
            pnlPostProject.Name = "pnlPostProject";
            pnlPostProject.Size = new Size(1385, 778);
            pnlPostProject.TabIndex = 0;
            // 
            // dtpDeadline
            // 
            dtpDeadline.BackColor = Color.DarkSlateBlue;
            dtpDeadline.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            dtpDeadline.ForeColor = Color.White;
            dtpDeadline.Location = new Point(432, 396);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(513, 42);
            dtpDeadline.TabIndex = 12;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.DarkSlateBlue;
            btnCancel.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(813, 597);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(180, 52);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtBudget
            // 
            txtBudget.BackColor = Color.DarkSlateBlue;
            txtBudget.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBudget.ForeColor = Color.Transparent;
            txtBudget.Location = new Point(432, 330);
            txtBudget.Name = "txtBudget";
            txtBudget.Size = new Size(513, 42);
            txtBudget.TabIndex = 9;
            // 
            // rtbDescription
            // 
            rtbDescription.BackColor = Color.DarkSlateBlue;
            rtbDescription.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rtbDescription.ForeColor = Color.Transparent;
            rtbDescription.Location = new Point(432, 189);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(513, 120);
            rtbDescription.TabIndex = 8;
            rtbDescription.Text = "";
            // 
            // txtProjectTitle
            // 
            txtProjectTitle.BackColor = Color.DarkSlateBlue;
            txtProjectTitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtProjectTitle.ForeColor = Color.Transparent;
            txtProjectTitle.Location = new Point(432, 121);
            txtProjectTitle.Name = "txtProjectTitle";
            txtProjectTitle.Size = new Size(513, 45);
            txtProjectTitle.TabIndex = 7;
            // 
            // btnPostProject
            // 
            btnPostProject.BackColor = Color.DarkSlateBlue;
            btnPostProject.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPostProject.ForeColor = Color.White;
            btnPostProject.Location = new Point(480, 597);
            btnPostProject.Name = "btnPostProject";
            btnPostProject.Size = new Size(238, 52);
            btnPostProject.TabIndex = 6;
            btnPostProject.Text = "+ Post Project";
            btnPostProject.UseVisualStyleBackColor = false;
            btnPostProject.Click += btnPostProject_Click;
            // 
            // lblDeadline
            // 
            lblDeadline.AutoSize = true;
            lblDeadline.BackColor = Color.Transparent;
            lblDeadline.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeadline.ForeColor = Color.Navy;
            lblDeadline.Location = new Point(261, 396);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(165, 38);
            lblDeadline.TabIndex = 5;
            lblDeadline.Text = "Deadline :";
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.BackColor = Color.Transparent;
            lblBudget.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBudget.ForeColor = Color.Navy;
            lblBudget.Location = new Point(285, 330);
            lblBudget.Name = "lblBudget";
            lblBudget.Size = new Size(141, 38);
            lblBudget.TabIndex = 4;
            lblBudget.Text = "Budget :";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.Navy;
            lblDescription.Location = new Point(222, 189);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(204, 38);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description :";
            // 
            // lblProjectTitle
            // 
            lblProjectTitle.AutoSize = true;
            lblProjectTitle.BackColor = Color.Transparent;
            lblProjectTitle.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProjectTitle.ForeColor = Color.Navy;
            lblProjectTitle.Location = new Point(186, 124);
            lblProjectTitle.Name = "lblProjectTitle";
            lblProjectTitle.Size = new Size(240, 42);
            lblProjectTitle.TabIndex = 2;
            lblProjectTitle.Text = " Project Title :";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(454, 58);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(437, 40);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Enter the project details below.";
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.BackColor = Color.Transparent;
            lblHeading.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.Navy;
            lblHeading.Location = new Point(513, 7);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(333, 51);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Post New Project";
            // 
            // lblRequiredSkills
            // 
            lblRequiredSkills.AutoSize = true;
            lblRequiredSkills.BackColor = Color.Transparent;
            lblRequiredSkills.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            lblRequiredSkills.ForeColor = Color.Navy;
            lblRequiredSkills.Location = new Point(167, 462);
            lblRequiredSkills.Name = "lblRequiredSkills";
            lblRequiredSkills.Size = new Size(259, 38);
            lblRequiredSkills.TabIndex = 13;
            lblRequiredSkills.Text = "Required Skills :";
            // 
            // clbSkills
            // 
            clbSkills.BackColor = Color.DarkSlateBlue;
            clbSkills.CheckOnClick = true;
            clbSkills.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            clbSkills.ForeColor = Color.White;
            clbSkills.FormattingEnabled = true;
            clbSkills.Location = new Point(432, 462);
            clbSkills.Name = "clbSkills";
            clbSkills.Size = new Size(513, 103);
            clbSkills.TabIndex = 14;
            // 
            // PostProjectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1385, 768);
            Controls.Add(pnlPostProject);
            Name = "PostProjectForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PostProjectForm";
            WindowState = FormWindowState.Maximized;
            pnlPostProject.ResumeLayout(false);
            pnlPostProject.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPostProject;
        private Label lblHeading;
        private Label lblDescription;
        private Label lblProjectTitle;
        private Label lblSubtitle;
        private Button btnPostProject;
        private Label lblDeadline;
        private Label lblBudget;
        private TextBox txtProjectTitle;
        private TextBox txtBudget;
        private RichTextBox rtbDescription;
        private Button btnCancel;
        private CustomDateTimePicker dtpDeadline;
        private CheckedListBox clbSkills;
        private Label lblRequiredSkills;
    }
}