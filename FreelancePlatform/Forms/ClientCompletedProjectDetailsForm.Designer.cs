namespace FreelancePlatform.Forms
{
    partial class ClientCompletedProjectDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientCompletedProjectDetailsForm));
            pnlCompletedProjectDetails = new Panel();
            lblTitle = new Label();
            txtProjectTitle = new TextBox();
            txtDescription = new TextBox();
            txtFreelancer = new TextBox();
            txtAgreedAmount = new TextBox();
            txtAssignedDate = new TextBox();
            txtStartDate = new TextBox();
            txtDeadline = new TextBox();
            txtCompletionDate = new TextBox();
            txtStatus = new TextBox();
            btnBack = new Button();
            pnlCompletedProjectDetails.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCompletedProjectDetails
            // 
            pnlCompletedProjectDetails.BackColor = Color.Transparent;
            pnlCompletedProjectDetails.Controls.Add(btnBack);
            pnlCompletedProjectDetails.Controls.Add(txtStatus);
            pnlCompletedProjectDetails.Controls.Add(txtCompletionDate);
            pnlCompletedProjectDetails.Controls.Add(txtDeadline);
            pnlCompletedProjectDetails.Controls.Add(txtStartDate);
            pnlCompletedProjectDetails.Controls.Add(txtAssignedDate);
            pnlCompletedProjectDetails.Controls.Add(txtAgreedAmount);
            pnlCompletedProjectDetails.Controls.Add(txtFreelancer);
            pnlCompletedProjectDetails.Controls.Add(txtDescription);
            pnlCompletedProjectDetails.Controls.Add(txtProjectTitle);
            pnlCompletedProjectDetails.Controls.Add(lblTitle);
            pnlCompletedProjectDetails.Location = new Point(74, 3);
            pnlCompletedProjectDetails.Name = "pnlCompletedProjectDetails";
            pnlCompletedProjectDetails.Size = new Size(1028, 708);
            pnlCompletedProjectDetails.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(242, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(495, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Completed Project Details";
            // 
            // txtProjectTitle
            // 
            txtProjectTitle.BackColor = Color.DarkSlateBlue;
            txtProjectTitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtProjectTitle.ForeColor = Color.White;
            txtProjectTitle.Location = new Point(153, 87);
            txtProjectTitle.Name = "txtProjectTitle";
            txtProjectTitle.ReadOnly = true;
            txtProjectTitle.Size = new Size(720, 39);
            txtProjectTitle.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.DarkSlateBlue;
            txtDescription.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(153, 144);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(720, 131);
            txtDescription.TabIndex = 2;
            // 
            // txtFreelancer
            // 
            txtFreelancer.BackColor = Color.DarkSlateBlue;
            txtFreelancer.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtFreelancer.ForeColor = Color.White;
            txtFreelancer.Location = new Point(153, 293);
            txtFreelancer.Name = "txtFreelancer";
            txtFreelancer.ReadOnly = true;
            txtFreelancer.Size = new Size(720, 39);
            txtFreelancer.TabIndex = 3;
            // 
            // txtAgreedAmount
            // 
            txtAgreedAmount.BackColor = Color.DarkSlateBlue;
            txtAgreedAmount.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtAgreedAmount.ForeColor = Color.White;
            txtAgreedAmount.Location = new Point(153, 351);
            txtAgreedAmount.Name = "txtAgreedAmount";
            txtAgreedAmount.ReadOnly = true;
            txtAgreedAmount.Size = new Size(720, 39);
            txtAgreedAmount.TabIndex = 4;
            // 
            // txtAssignedDate
            // 
            txtAssignedDate.BackColor = Color.DarkSlateBlue;
            txtAssignedDate.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtAssignedDate.ForeColor = Color.White;
            txtAssignedDate.Location = new Point(153, 410);
            txtAssignedDate.Name = "txtAssignedDate";
            txtAssignedDate.ReadOnly = true;
            txtAssignedDate.Size = new Size(720, 39);
            txtAssignedDate.TabIndex = 5;
            // 
            // txtStartDate
            // 
            txtStartDate.BackColor = Color.DarkSlateBlue;
            txtStartDate.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtStartDate.ForeColor = Color.White;
            txtStartDate.Location = new Point(153, 455);
            txtStartDate.Name = "txtStartDate";
            txtStartDate.ReadOnly = true;
            txtStartDate.Size = new Size(720, 39);
            txtStartDate.TabIndex = 6;
            // 
            // txtDeadline
            // 
            txtDeadline.BackColor = Color.DarkSlateBlue;
            txtDeadline.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtDeadline.ForeColor = Color.White;
            txtDeadline.Location = new Point(153, 510);
            txtDeadline.Name = "txtDeadline";
            txtDeadline.Size = new Size(720, 39);
            txtDeadline.TabIndex = 7;
            // 
            // txtCompletionDate
            // 
            txtCompletionDate.BackColor = Color.DarkSlateBlue;
            txtCompletionDate.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtCompletionDate.ForeColor = Color.White;
            txtCompletionDate.Location = new Point(153, 567);
            txtCompletionDate.Name = "txtCompletionDate";
            txtCompletionDate.ReadOnly = true;
            txtCompletionDate.Size = new Size(720, 39);
            txtCompletionDate.TabIndex = 8;
            // 
            // txtStatus
            // 
            txtStatus.BackColor = Color.DarkSlateBlue;
            txtStatus.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtStatus.ForeColor = Color.White;
            txtStatus.Location = new Point(153, 619);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(720, 39);
            txtStatus.TabIndex = 9;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(419, 662);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(169, 43);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // ClientCompletedProjectDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1170, 711);
            Controls.Add(pnlCompletedProjectDetails);
            Name = "ClientCompletedProjectDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientCompletedProjectDetailsForm";
            WindowState = FormWindowState.Maximized;
            pnlCompletedProjectDetails.ResumeLayout(false);
            pnlCompletedProjectDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCompletedProjectDetails;
        private TextBox txtAgreedAmount;
        private TextBox txtFreelancer;
        private TextBox txtDescription;
        private TextBox txtProjectTitle;
        private Label lblTitle;
        private TextBox txtStatus;
        private TextBox txtCompletionDate;
        private TextBox txtDeadline;
        private TextBox txtStartDate;
        private TextBox txtAssignedDate;
        private Button btnBack;
    }
}