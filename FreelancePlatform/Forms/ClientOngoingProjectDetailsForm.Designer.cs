namespace FreelancePlatform.Forms
{
    partial class ClientOngoingProjectDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientOngoingProjectDetailsForm));
            panel1 = new Panel();
            lblTitle = new Label();
            txtProjectTitle = new TextBox();
            txtDescription = new TextBox();
            txtFreelancer = new TextBox();
            txtEmail = new TextBox();
            txtAgreedAmount = new TextBox();
            txtAssignedDate = new TextBox();
            txtStartDate = new TextBox();
            txtDeadline = new TextBox();
            txtProgress = new TextBox();
            txtStatus = new TextBox();
            btnBack = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(txtStatus);
            panel1.Controls.Add(txtProgress);
            panel1.Controls.Add(txtDeadline);
            panel1.Controls.Add(txtStartDate);
            panel1.Controls.Add(txtAssignedDate);
            panel1.Controls.Add(txtAgreedAmount);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtFreelancer);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(txtProjectTitle);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(56, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1057, 712);
            panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(314, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(459, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Ongoing Project Details";
            // 
            // txtProjectTitle
            // 
            txtProjectTitle.BackColor = Color.DarkSlateBlue;
            txtProjectTitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtProjectTitle.ForeColor = Color.White;
            txtProjectTitle.Location = new Point(127, 95);
            txtProjectTitle.Name = "txtProjectTitle";
            txtProjectTitle.ReadOnly = true;
            txtProjectTitle.Size = new Size(786, 39);
            txtProjectTitle.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.DarkSlateBlue;
            txtDescription.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(127, 140);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(786, 136);
            txtDescription.TabIndex = 2;
            // 
            // txtFreelancer
            // 
            txtFreelancer.BackColor = Color.DarkSlateBlue;
            txtFreelancer.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFreelancer.ForeColor = Color.White;
            txtFreelancer.Location = new Point(127, 331);
            txtFreelancer.Name = "txtFreelancer";
            txtFreelancer.Size = new Size(786, 39);
            txtFreelancer.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.DarkSlateBlue;
            txtEmail.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(127, 297);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(786, 39);
            txtEmail.TabIndex = 4;
            // 
            // txtAgreedAmount
            // 
            txtAgreedAmount.BackColor = Color.DarkSlateBlue;
            txtAgreedAmount.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtAgreedAmount.ForeColor = Color.White;
            txtAgreedAmount.Location = new Point(127, 342);
            txtAgreedAmount.Name = "txtAgreedAmount";
            txtAgreedAmount.ReadOnly = true;
            txtAgreedAmount.Size = new Size(786, 39);
            txtAgreedAmount.TabIndex = 5;
            // 
            // txtAssignedDate
            // 
            txtAssignedDate.BackColor = Color.DarkSlateBlue;
            txtAssignedDate.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtAssignedDate.ForeColor = Color.White;
            txtAssignedDate.Location = new Point(127, 398);
            txtAssignedDate.Name = "txtAssignedDate";
            txtAssignedDate.ReadOnly = true;
            txtAssignedDate.Size = new Size(786, 39);
            txtAssignedDate.TabIndex = 6;
            // 
            // txtStartDate
            // 
            txtStartDate.BackColor = Color.DarkSlateBlue;
            txtStartDate.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtStartDate.ForeColor = Color.White;
            txtStartDate.Location = new Point(127, 453);
            txtStartDate.Name = "txtStartDate";
            txtStartDate.ReadOnly = true;
            txtStartDate.Size = new Size(786, 39);
            txtStartDate.TabIndex = 7;
            // 
            // txtDeadline
            // 
            txtDeadline.BackColor = Color.DarkSlateBlue;
            txtDeadline.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtDeadline.ForeColor = Color.White;
            txtDeadline.Location = new Point(127, 498);
            txtDeadline.Name = "txtDeadline";
            txtDeadline.ReadOnly = true;
            txtDeadline.Size = new Size(786, 39);
            txtDeadline.TabIndex = 8;
            // 
            // txtProgress
            // 
            txtProgress.BackColor = Color.DarkSlateBlue;
            txtProgress.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtProgress.ForeColor = Color.White;
            txtProgress.Location = new Point(127, 552);
            txtProgress.Name = "txtProgress";
            txtProgress.ReadOnly = true;
            txtProgress.Size = new Size(786, 39);
            txtProgress.TabIndex = 9;
            // 
            // txtStatus
            // 
            txtStatus.BackColor = Color.DarkSlateBlue;
            txtStatus.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            txtStatus.ForeColor = Color.White;
            txtStatus.Location = new Point(127, 606);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(786, 39);
            txtStatus.TabIndex = 10;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(444, 651);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 43);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // ClientOngoingProjectDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1166, 714);
            Controls.Add(panel1);
            Name = "ClientOngoingProjectDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientOngoingProjectDetailsForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtDescription;
        private TextBox txtProjectTitle;
        private Label lblTitle;
        private TextBox txtAssignedDate;
        private TextBox txtAgreedAmount;
        private TextBox txtEmail;
        private TextBox txtFreelancer;
        private TextBox txtStatus;
        private TextBox txtProgress;
        private TextBox txtDeadline;
        private TextBox txtStartDate;
        private Button btnBack;
    }
}