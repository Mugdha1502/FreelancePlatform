namespace FreelancePlatform.Forms
{
    partial class FreelancerOngoingProjectDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancerOngoingProjectDetailsForm));
            pnlOngoingDetails = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblProjectTitle = new Label();
            txtProjectTitle = new TextBox();
            lblClient = new Label();
            txtClient = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblAgreedAmount = new Label();
            txtAgreedAmount = new TextBox();
            lblStartDate = new Label();
            txtStartDate = new TextBox();
            lblDeadline = new Label();
            txtDeadline = new TextBox();
            lblStatus = new Label();
            txtStatus = new TextBox();
            lblProgress = new Label();
            cmbProgress = new ComboBox();
            btnUpdateProgress = new Button();
            btnMarkCompleted = new Button();
            btnBack = new Button();
            pnlOngoingDetails.SuspendLayout();
            SuspendLayout();
            // 
            // pnlOngoingDetails
            // 
            pnlOngoingDetails.BackColor = Color.Transparent;
            pnlOngoingDetails.BackgroundImage = (Image)resources.GetObject("pnlOngoingDetails.BackgroundImage");
            pnlOngoingDetails.BackgroundImageLayout = ImageLayout.Stretch;
            pnlOngoingDetails.Controls.Add(lblTitle);
            pnlOngoingDetails.Controls.Add(lblSubtitle);
            pnlOngoingDetails.Controls.Add(lblProjectTitle);
            pnlOngoingDetails.Controls.Add(txtProjectTitle);
            pnlOngoingDetails.Controls.Add(lblClient);
            pnlOngoingDetails.Controls.Add(txtClient);
            pnlOngoingDetails.Controls.Add(lblDescription);
            pnlOngoingDetails.Controls.Add(txtDescription);
            pnlOngoingDetails.Controls.Add(lblAgreedAmount);
            pnlOngoingDetails.Controls.Add(txtAgreedAmount);
            pnlOngoingDetails.Controls.Add(lblStartDate);
            pnlOngoingDetails.Controls.Add(txtStartDate);
            pnlOngoingDetails.Controls.Add(lblDeadline);
            pnlOngoingDetails.Controls.Add(txtDeadline);
            pnlOngoingDetails.Controls.Add(lblStatus);
            pnlOngoingDetails.Controls.Add(txtStatus);
            pnlOngoingDetails.Controls.Add(lblProgress);
            pnlOngoingDetails.Controls.Add(cmbProgress);
            pnlOngoingDetails.Controls.Add(btnUpdateProgress);
            pnlOngoingDetails.Controls.Add(btnMarkCompleted);
            pnlOngoingDetails.Controls.Add(btnBack);
            pnlOngoingDetails.Location = new Point(0, 0);
            pnlOngoingDetails.Name = "pnlOngoingDetails";
            pnlOngoingDetails.Size = new Size(1280, 760);
            pnlOngoingDetails.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblTitle.Location = new Point(440, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(518, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Ongoing Project Details";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Georgia", 14F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblSubtitle.Location = new Point(465, 76);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(377, 29);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and update project progress";
            // 
            // lblProjectTitle
            // 
            lblProjectTitle.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProjectTitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblProjectTitle.Location = new Point(164, 132);
            lblProjectTitle.Name = "lblProjectTitle";
            lblProjectTitle.Size = new Size(280, 31);
            lblProjectTitle.TabIndex = 2;
            lblProjectTitle.Text = "Project Title:";
            lblProjectTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtProjectTitle
            // 
            txtProjectTitle.BackColor = Color.FromArgb(72, 61, 139);
            txtProjectTitle.BorderStyle = BorderStyle.FixedSingle;
            txtProjectTitle.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProjectTitle.ForeColor = Color.White;
            txtProjectTitle.Location = new Point(460, 132);
            txtProjectTitle.Name = "txtProjectTitle";
            txtProjectTitle.ReadOnly = true;
            txtProjectTitle.Size = new Size(560, 30);
            txtProjectTitle.TabIndex = 3;
            // 
            // lblClient
            // 
            lblClient.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClient.ForeColor = Color.FromArgb(30, 27, 75);
            lblClient.Location = new Point(164, 176);
            lblClient.Name = "lblClient";
            lblClient.Size = new Size(280, 31);
            lblClient.TabIndex = 4;
            lblClient.Text = "Client:";
            lblClient.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtClient
            // 
            txtClient.BackColor = Color.FromArgb(72, 61, 139);
            txtClient.BorderStyle = BorderStyle.FixedSingle;
            txtClient.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClient.ForeColor = Color.White;
            txtClient.Location = new Point(460, 176);
            txtClient.Name = "txtClient";
            txtClient.ReadOnly = true;
            txtClient.Size = new Size(560, 30);
            txtClient.TabIndex = 5;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(30, 27, 75);
            lblDescription.Location = new Point(164, 220);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(280, 31);
            lblDescription.TabIndex = 6;
            lblDescription.Text = "Description:";
            lblDescription.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.FromArgb(72, 61, 139);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(460, 220);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(560, 80);
            txtDescription.TabIndex = 7;
            // 
            // lblAgreedAmount
            // 
            lblAgreedAmount.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgreedAmount.ForeColor = Color.FromArgb(30, 27, 75);
            lblAgreedAmount.Location = new Point(164, 314);
            lblAgreedAmount.Name = "lblAgreedAmount";
            lblAgreedAmount.Size = new Size(280, 31);
            lblAgreedAmount.TabIndex = 8;
            lblAgreedAmount.Text = "Agreed Amount:";
            lblAgreedAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAgreedAmount
            // 
            txtAgreedAmount.BackColor = Color.FromArgb(72, 61, 139);
            txtAgreedAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAgreedAmount.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAgreedAmount.ForeColor = Color.White;
            txtAgreedAmount.Location = new Point(460, 314);
            txtAgreedAmount.Name = "txtAgreedAmount";
            txtAgreedAmount.ReadOnly = true;
            txtAgreedAmount.Size = new Size(560, 30);
            txtAgreedAmount.TabIndex = 9;
            // 
            // lblStartDate
            // 
            lblStartDate.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartDate.ForeColor = Color.FromArgb(30, 27, 75);
            lblStartDate.Location = new Point(164, 358);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(280, 31);
            lblStartDate.TabIndex = 10;
            lblStartDate.Text = "Start Date:";
            lblStartDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtStartDate
            // 
            txtStartDate.BackColor = Color.FromArgb(72, 61, 139);
            txtStartDate.BorderStyle = BorderStyle.FixedSingle;
            txtStartDate.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStartDate.ForeColor = Color.White;
            txtStartDate.Location = new Point(460, 358);
            txtStartDate.Name = "txtStartDate";
            txtStartDate.ReadOnly = true;
            txtStartDate.Size = new Size(560, 30);
            txtStartDate.TabIndex = 11;
            // 
            // lblDeadline
            // 
            lblDeadline.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeadline.ForeColor = Color.FromArgb(30, 27, 75);
            lblDeadline.Location = new Point(164, 402);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(280, 31);
            lblDeadline.TabIndex = 12;
            lblDeadline.Text = "Deadline:";
            lblDeadline.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDeadline
            // 
            txtDeadline.BackColor = Color.FromArgb(72, 61, 139);
            txtDeadline.BorderStyle = BorderStyle.FixedSingle;
            txtDeadline.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDeadline.ForeColor = Color.White;
            txtDeadline.Location = new Point(460, 402);
            txtDeadline.Name = "txtDeadline";
            txtDeadline.ReadOnly = true;
            txtDeadline.Size = new Size(560, 30);
            txtDeadline.TabIndex = 13;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(30, 27, 75);
            lblStatus.Location = new Point(164, 446);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(280, 31);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "Status:";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtStatus
            // 
            txtStatus.BackColor = Color.FromArgb(72, 61, 139);
            txtStatus.BorderStyle = BorderStyle.FixedSingle;
            txtStatus.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStatus.ForeColor = Color.White;
            txtStatus.Location = new Point(460, 446);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(560, 30);
            txtStatus.TabIndex = 15;
            // 
            // lblProgress
            // 
            lblProgress.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgress.ForeColor = Color.FromArgb(30, 27, 75);
            lblProgress.Location = new Point(164, 490);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(280, 31);
            lblProgress.TabIndex = 16;
            lblProgress.Text = "Progress:";
            lblProgress.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbProgress
            // 
            cmbProgress.BackColor = Color.FromArgb(72, 61, 139);
            cmbProgress.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProgress.FlatStyle = FlatStyle.Flat;
            cmbProgress.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbProgress.ForeColor = Color.White;
            cmbProgress.FormattingEnabled = true;
            cmbProgress.Items.AddRange(new object[] { "0%", "25%", "50%", "75%", "100%" });
            cmbProgress.Location = new Point(460, 490);
            cmbProgress.Name = "cmbProgress";
            cmbProgress.Size = new Size(180, 32);
            cmbProgress.TabIndex = 17;
            // 
            // btnUpdateProgress
            // 
            btnUpdateProgress.BackColor = Color.FromArgb(72, 61, 139);
            btnUpdateProgress.Cursor = Cursors.Hand;
            btnUpdateProgress.FlatAppearance.BorderSize = 0;
            btnUpdateProgress.FlatStyle = FlatStyle.Flat;
            btnUpdateProgress.Font = new Font("Georgia", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateProgress.ForeColor = Color.White;
            btnUpdateProgress.Location = new Point(530, 552);
            btnUpdateProgress.Name = "btnUpdateProgress";
            btnUpdateProgress.Size = new Size(220, 44);
            btnUpdateProgress.TabIndex = 18;
            btnUpdateProgress.Text = "Update Progress";
            btnUpdateProgress.UseVisualStyleBackColor = false;
            // 
            // btnMarkCompleted
            // 
            btnMarkCompleted.BackColor = Color.FromArgb(72, 61, 139);
            btnMarkCompleted.Cursor = Cursors.Hand;
            btnMarkCompleted.FlatAppearance.BorderSize = 0;
            btnMarkCompleted.FlatStyle = FlatStyle.Flat;
            btnMarkCompleted.Font = new Font("Georgia", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMarkCompleted.ForeColor = Color.White;
            btnMarkCompleted.Location = new Point(530, 606);
            btnMarkCompleted.Name = "btnMarkCompleted";
            btnMarkCompleted.Size = new Size(220, 44);
            btnMarkCompleted.TabIndex = 19;
            btnMarkCompleted.Text = "Mark as Completed";
            btnMarkCompleted.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(106, 90, 205);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Georgia", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(580, 660);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 44);
            btnBack.TabIndex = 20;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // FreelancerOngoingProjectDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlOngoingDetails);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FreelancerOngoingProjectDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ongoing Project Details";
            pnlOngoingDetails.ResumeLayout(false);
            pnlOngoingDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlOngoingDetails;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblProjectTitle;
        private TextBox txtProjectTitle;
        private Label lblClient;
        private TextBox txtClient;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblAgreedAmount;
        private TextBox txtAgreedAmount;
        private Label lblStartDate;
        private TextBox txtStartDate;
        private Label lblDeadline;
        private TextBox txtDeadline;
        private Label lblStatus;
        private TextBox txtStatus;
        private Label lblProgress;
        private ComboBox cmbProgress;
        private Button btnUpdateProgress;
        private Button btnMarkCompleted;
        private Button btnBack;
    }
}
