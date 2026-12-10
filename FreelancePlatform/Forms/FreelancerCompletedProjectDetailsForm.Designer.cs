namespace FreelancePlatform.Forms
{
    partial class FreelancerCompletedProjectDetailsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancerCompletedProjectDetailsForm));
            pnlCompletedDetails = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblProjectTitle = new Label();
            lblProjectTitleValue = new Label();
            lblClientName = new Label();
            lblClientNameValue = new Label();
            lblDescription = new Label();
            lblDescriptionValue = new Label();
            lblAgreedAmount = new Label();
            lblAgreedAmountValue = new Label();
            lblAssignedDate = new Label();
            lblAssignedDateValue = new Label();
            lblStartDate = new Label();
            lblStartDateValue = new Label();
            lblAgreedDeadline = new Label();
            lblAgreedDeadlineValue = new Label();
            lblCompletionDate = new Label();
            lblCompletionDateValue = new Label();
            lblStatus = new Label();
            lblStatusValue = new Label();
            btnBack = new Button();
            pnlCompletedDetails.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCompletedDetails
            // 
            pnlCompletedDetails.BackColor = Color.Transparent;
            pnlCompletedDetails.BackgroundImage = (Image)resources.GetObject("pnlCompletedDetails.BackgroundImage");
            pnlCompletedDetails.BackgroundImageLayout = ImageLayout.Stretch;
            pnlCompletedDetails.Controls.Add(lblTitle);
            pnlCompletedDetails.Controls.Add(lblSubtitle);
            pnlCompletedDetails.Controls.Add(lblProjectTitle);
            pnlCompletedDetails.Controls.Add(lblProjectTitleValue);
            pnlCompletedDetails.Controls.Add(lblClientName);
            pnlCompletedDetails.Controls.Add(lblClientNameValue);
            pnlCompletedDetails.Controls.Add(lblDescription);
            pnlCompletedDetails.Controls.Add(lblDescriptionValue);
            pnlCompletedDetails.Controls.Add(lblAgreedAmount);
            pnlCompletedDetails.Controls.Add(lblAgreedAmountValue);
            pnlCompletedDetails.Controls.Add(lblAssignedDate);
            pnlCompletedDetails.Controls.Add(lblAssignedDateValue);
            pnlCompletedDetails.Controls.Add(lblStartDate);
            pnlCompletedDetails.Controls.Add(lblStartDateValue);
            pnlCompletedDetails.Controls.Add(lblAgreedDeadline);
            pnlCompletedDetails.Controls.Add(lblAgreedDeadlineValue);
            pnlCompletedDetails.Controls.Add(lblCompletionDate);
            pnlCompletedDetails.Controls.Add(lblCompletionDateValue);
            pnlCompletedDetails.Controls.Add(lblStatus);
            pnlCompletedDetails.Controls.Add(lblStatusValue);
            pnlCompletedDetails.Controls.Add(btnBack);
            pnlCompletedDetails.Location = new Point(0, 0);
            pnlCompletedDetails.Name = "pnlCompletedDetails";
            pnlCompletedDetails.Size = new Size(1280, 760);
            pnlCompletedDetails.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblTitle.Location = new Point(420, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(560, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Completed Project Details";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Georgia", 14F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblSubtitle.Location = new Point(460, 76);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(400, 29);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View completed project information";
            // 
            // lblProjectTitle
            // 
            lblProjectTitle.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProjectTitle.ForeColor = Color.FromArgb(30, 27, 75);
            lblProjectTitle.Location = new Point(164, 140);
            lblProjectTitle.Name = "lblProjectTitle";
            lblProjectTitle.Size = new Size(280, 30);
            lblProjectTitle.TabIndex = 2;
            lblProjectTitle.Text = "Project Title:";
            lblProjectTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblProjectTitleValue
            // 
            lblProjectTitleValue.AutoEllipsis = true;
            lblProjectTitleValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProjectTitleValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblProjectTitleValue.Location = new Point(460, 140);
            lblProjectTitleValue.Name = "lblProjectTitleValue";
            lblProjectTitleValue.Size = new Size(660, 30);
            lblProjectTitleValue.TabIndex = 3;
            lblProjectTitleValue.Text = "-";
            lblProjectTitleValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblClientName
            // 
            lblClientName.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClientName.ForeColor = Color.FromArgb(30, 27, 75);
            lblClientName.Location = new Point(164, 184);
            lblClientName.Name = "lblClientName";
            lblClientName.Size = new Size(280, 30);
            lblClientName.TabIndex = 4;
            lblClientName.Text = "Client Name:";
            lblClientName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblClientNameValue
            // 
            lblClientNameValue.AutoEllipsis = true;
            lblClientNameValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientNameValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblClientNameValue.Location = new Point(460, 184);
            lblClientNameValue.Name = "lblClientNameValue";
            lblClientNameValue.Size = new Size(660, 30);
            lblClientNameValue.TabIndex = 5;
            lblClientNameValue.Text = "-";
            lblClientNameValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(30, 27, 75);
            lblDescription.Location = new Point(164, 228);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(280, 96);
            lblDescription.TabIndex = 6;
            lblDescription.Text = "Description:";
            lblDescription.TextAlign = ContentAlignment.TopRight;
            // 
            // lblDescriptionValue
            // 
            lblDescriptionValue.AutoEllipsis = true;
            lblDescriptionValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescriptionValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblDescriptionValue.Location = new Point(460, 228);
            lblDescriptionValue.Name = "lblDescriptionValue";
            lblDescriptionValue.Size = new Size(660, 96);
            lblDescriptionValue.TabIndex = 7;
            lblDescriptionValue.Text = "-";
            // 
            // lblAgreedAmount
            // 
            lblAgreedAmount.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgreedAmount.ForeColor = Color.FromArgb(30, 27, 75);
            lblAgreedAmount.Location = new Point(164, 338);
            lblAgreedAmount.Name = "lblAgreedAmount";
            lblAgreedAmount.Size = new Size(280, 30);
            lblAgreedAmount.TabIndex = 8;
            lblAgreedAmount.Text = "Agreed Amount:";
            lblAgreedAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAgreedAmountValue
            // 
            lblAgreedAmountValue.AutoEllipsis = true;
            lblAgreedAmountValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgreedAmountValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblAgreedAmountValue.Location = new Point(460, 338);
            lblAgreedAmountValue.Name = "lblAgreedAmountValue";
            lblAgreedAmountValue.Size = new Size(660, 30);
            lblAgreedAmountValue.TabIndex = 9;
            lblAgreedAmountValue.Text = "-";
            lblAgreedAmountValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAssignedDate
            // 
            lblAssignedDate.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedDate.ForeColor = Color.FromArgb(30, 27, 75);
            lblAssignedDate.Location = new Point(164, 382);
            lblAssignedDate.Name = "lblAssignedDate";
            lblAssignedDate.Size = new Size(280, 30);
            lblAssignedDate.TabIndex = 10;
            lblAssignedDate.Text = "Assigned Date:";
            lblAssignedDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAssignedDateValue
            // 
            lblAssignedDateValue.AutoEllipsis = true;
            lblAssignedDateValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAssignedDateValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblAssignedDateValue.Location = new Point(460, 382);
            lblAssignedDateValue.Name = "lblAssignedDateValue";
            lblAssignedDateValue.Size = new Size(660, 30);
            lblAssignedDateValue.TabIndex = 11;
            lblAssignedDateValue.Text = "-";
            lblAssignedDateValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStartDate
            // 
            lblStartDate.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartDate.ForeColor = Color.FromArgb(30, 27, 75);
            lblStartDate.Location = new Point(164, 426);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(280, 30);
            lblStartDate.TabIndex = 12;
            lblStartDate.Text = "Start Date:";
            lblStartDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStartDateValue
            // 
            lblStartDateValue.AutoEllipsis = true;
            lblStartDateValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStartDateValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblStartDateValue.Location = new Point(460, 426);
            lblStartDateValue.Name = "lblStartDateValue";
            lblStartDateValue.Size = new Size(660, 30);
            lblStartDateValue.TabIndex = 13;
            lblStartDateValue.Text = "-";
            lblStartDateValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAgreedDeadline
            // 
            lblAgreedDeadline.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgreedDeadline.ForeColor = Color.FromArgb(30, 27, 75);
            lblAgreedDeadline.Location = new Point(164, 470);
            lblAgreedDeadline.Name = "lblAgreedDeadline";
            lblAgreedDeadline.Size = new Size(280, 30);
            lblAgreedDeadline.TabIndex = 14;
            lblAgreedDeadline.Text = "Agreed Deadline:";
            lblAgreedDeadline.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblAgreedDeadlineValue
            // 
            lblAgreedDeadlineValue.AutoEllipsis = true;
            lblAgreedDeadlineValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgreedDeadlineValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblAgreedDeadlineValue.Location = new Point(460, 470);
            lblAgreedDeadlineValue.Name = "lblAgreedDeadlineValue";
            lblAgreedDeadlineValue.Size = new Size(660, 30);
            lblAgreedDeadlineValue.TabIndex = 15;
            lblAgreedDeadlineValue.Text = "-";
            lblAgreedDeadlineValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCompletionDate
            // 
            lblCompletionDate.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletionDate.ForeColor = Color.FromArgb(30, 27, 75);
            lblCompletionDate.Location = new Point(164, 514);
            lblCompletionDate.Name = "lblCompletionDate";
            lblCompletionDate.Size = new Size(280, 30);
            lblCompletionDate.TabIndex = 16;
            lblCompletionDate.Text = "Completion Date:";
            lblCompletionDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCompletionDateValue
            // 
            lblCompletionDateValue.AutoEllipsis = true;
            lblCompletionDateValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCompletionDateValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblCompletionDateValue.Location = new Point(460, 514);
            lblCompletionDateValue.Name = "lblCompletionDateValue";
            lblCompletionDateValue.Size = new Size(660, 30);
            lblCompletionDateValue.TabIndex = 17;
            lblCompletionDateValue.Text = "-";
            lblCompletionDateValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(30, 27, 75);
            lblStatus.Location = new Point(164, 558);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(280, 30);
            lblStatus.TabIndex = 18;
            lblStatus.Text = "Status:";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoEllipsis = true;
            lblStatusValue.Font = new Font("Georgia", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusValue.ForeColor = Color.FromArgb(30, 27, 75);
            lblStatusValue.Location = new Point(460, 558);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(660, 30);
            lblStatusValue.TabIndex = 19;
            lblStatusValue.Text = "-";
            lblStatusValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(106, 90, 205);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Georgia", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(580, 664);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 44);
            btnBack.TabIndex = 20;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // FreelancerCompletedProjectDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlCompletedDetails);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FreelancerCompletedProjectDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Completed Project Details";
            pnlCompletedDetails.ResumeLayout(false);
            pnlCompletedDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCompletedDetails;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblProjectTitle;
        private Label lblProjectTitleValue;
        private Label lblClientName;
        private Label lblClientNameValue;
        private Label lblDescription;
        private Label lblDescriptionValue;
        private Label lblAgreedAmount;
        private Label lblAgreedAmountValue;
        private Label lblAssignedDate;
        private Label lblAssignedDateValue;
        private Label lblStartDate;
        private Label lblStartDateValue;
        private Label lblAgreedDeadline;
        private Label lblAgreedDeadlineValue;
        private Label lblCompletionDate;
        private Label lblCompletionDateValue;
        private Label lblStatus;
        private Label lblStatusValue;
        private Button btnBack;
    }
}
