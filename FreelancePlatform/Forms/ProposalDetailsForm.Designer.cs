namespace FreelancePlatform.Forms
{
    partial class ProposalDetailsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed;
        /// otherwise, false.
        /// </param>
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
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(
                    typeof(ProposalDetailsForm)
                );

            panel1 = new Panel();

            lblStatusValue = new Label();
            lblSubmissionValue = new Label();
            lblEstimatedValue = new Label();

            txtMessage = new TextBox();

            lblAmountValue = new Label();
            lblProjectValue = new Label();

            btnBack = new Button();

            lblStatus = new Label();
            lblSubmissionDate = new Label();
            lblEstimatedCompletion = new Label();
            lblProposalMessage = new Label();
            lblProposedAmount = new Label();
            lblProject = new Label();
            lblTitle = new Label();

            panel1.SuspendLayout();
            SuspendLayout();

            // =====================================================
            // panel1
            // =====================================================

            panel1.BackColor = Color.Transparent;

            panel1.Controls.Add(lblStatusValue);
            panel1.Controls.Add(lblSubmissionValue);
            panel1.Controls.Add(lblEstimatedValue);
            panel1.Controls.Add(txtMessage);
            panel1.Controls.Add(lblAmountValue);
            panel1.Controls.Add(lblProjectValue);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(lblSubmissionDate);
            panel1.Controls.Add(lblEstimatedCompletion);
            panel1.Controls.Add(lblProposalMessage);
            panel1.Controls.Add(lblProposedAmount);
            panel1.Controls.Add(lblProject);
            panel1.Controls.Add(lblTitle);

            panel1.Font = new Font(
                "Times New Roman",
                19.8000011F,
                FontStyle.Bold,
                GraphicsUnit.Point,
                0
            );

            panel1.ForeColor = Color.Navy;

            panel1.Location = new Point(131, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(1063, 697);
            panel1.TabIndex = 0;


            // =====================================================
            // TITLE
            // =====================================================

            lblTitle.AutoSize = true;

            lblTitle.Font = new Font(
                "Times New Roman",
                25.8000011F,
                FontStyle.Bold | FontStyle.Italic,
                GraphicsUnit.Point,
                0
            );

            lblTitle.ForeColor = Color.Navy;

            lblTitle.Location =
                new Point(359, 25);

            lblTitle.Name = "lblTitle";

            lblTitle.Size =
                new Size(332, 51);

            lblTitle.TabIndex = 0;

            lblTitle.Text =
                "Proposal Details";


            // =====================================================
            // PROJECT LABEL
            // =====================================================

            lblProject.AutoSize = true;

            lblProject.Location =
                new Point(220, 130);

            lblProject.Name =
                "lblProject";

            lblProject.Size =
                new Size(141, 38);

            lblProject.TabIndex = 1;

            lblProject.Text =
                "Project :";


            // =====================================================
            // PROJECT VALUE
            // =====================================================

            lblProjectValue.AutoSize = true;

            lblProjectValue.Location =
                new Point(400, 130);

            lblProjectValue.Name =
                "lblProjectValue";

            lblProjectValue.Size =
                new Size(0, 38);

            lblProjectValue.TabIndex = 8;


            // =====================================================
            // PROPOSED AMOUNT LABEL
            // =====================================================

            lblProposedAmount.AutoSize = true;

            lblProposedAmount.Location =
                new Point(63, 195);

            lblProposedAmount.Name =
                "lblProposedAmount";

            lblProposedAmount.Size =
                new Size(298, 38);

            lblProposedAmount.TabIndex = 2;

            lblProposedAmount.Text =
                "Proposed Amount :";


            // =====================================================
            // PROPOSED AMOUNT VALUE
            // =====================================================

            lblAmountValue.AutoSize = true;

            lblAmountValue.Location =
                new Point(400, 195);

            lblAmountValue.Name =
                "lblAmountValue";

            lblAmountValue.Size =
                new Size(0, 38);

            lblAmountValue.TabIndex = 9;


            // =====================================================
            // PROPOSAL MESSAGE LABEL
            // =====================================================

            lblProposalMessage.AutoSize = true;

            lblProposalMessage.Location =
                new Point(66, 260);

            lblProposalMessage.Name =
                "lblProposalMessage";

            lblProposalMessage.Size =
                new Size(295, 38);

            lblProposalMessage.TabIndex = 3;

            lblProposalMessage.Text =
                "Proposal Message :";


            // =====================================================
            // PROPOSAL MESSAGE TEXTBOX
            // =====================================================

            txtMessage.BackColor =
                Color.Lavender;

            txtMessage.BorderStyle =
                BorderStyle.FixedSingle;

            txtMessage.Font = new Font(
                "Times New Roman",
                16.2F,
                FontStyle.Bold,
                GraphicsUnit.Point,
                0
            );

            txtMessage.ForeColor =
                Color.Navy;

            txtMessage.Location =
                new Point(400, 260);

            txtMessage.Multiline = true;

            txtMessage.Name =
                "txtMessage";

            txtMessage.ReadOnly = true;

            txtMessage.ScrollBars =
                ScrollBars.Vertical;

            txtMessage.Size =
                new Size(550, 120);

            txtMessage.TabIndex = 10;

            txtMessage.WordWrap = true;


            // =====================================================
            // ESTIMATED COMPLETION LABEL
            // =====================================================

            lblEstimatedCompletion.AutoSize = true;

            lblEstimatedCompletion.Location =
                new Point(0, 410);

            lblEstimatedCompletion.Name =
                "lblEstimatedCompletion";

            lblEstimatedCompletion.Size =
                new Size(363, 38);

            lblEstimatedCompletion.TabIndex = 4;

            lblEstimatedCompletion.Text =
                "Estimated Completion :";


            // =====================================================
            // ESTIMATED COMPLETION VALUE
            // =====================================================

            lblEstimatedValue.AutoSize = true;

            lblEstimatedValue.Location =
                new Point(400, 410);

            lblEstimatedValue.Name =
                "lblEstimatedValue";

            lblEstimatedValue.Size =
                new Size(0, 38);

            lblEstimatedValue.TabIndex = 11;


            // =====================================================
            // SUBMISSION DATE LABEL
            // =====================================================

            lblSubmissionDate.AutoSize = true;

            lblSubmissionDate.Location =
                new Point(81, 475);

            lblSubmissionDate.Name =
                "lblSubmissionDate";

            lblSubmissionDate.Size =
                new Size(280, 38);

            lblSubmissionDate.TabIndex = 5;

            lblSubmissionDate.Text =
                "Submission Date :";


            // =====================================================
            // SUBMISSION DATE VALUE
            // =====================================================

            lblSubmissionValue.AutoSize = true;

            lblSubmissionValue.Location =
                new Point(400, 475);

            lblSubmissionValue.Name =
                "lblSubmissionValue";

            lblSubmissionValue.Size =
                new Size(0, 38);

            lblSubmissionValue.TabIndex = 12;


            // =====================================================
            // STATUS LABEL
            // =====================================================

            lblStatus.AutoSize = true;

            lblStatus.Location =
                new Point(234, 540);

            lblStatus.Name =
                "lblStatus";

            lblStatus.Size =
                new Size(127, 38);

            lblStatus.TabIndex = 6;

            lblStatus.Text =
                "Status :";


            // =====================================================
            // STATUS VALUE
            // =====================================================

            lblStatusValue.AutoSize = true;

            lblStatusValue.Location =
                new Point(400, 540);

            lblStatusValue.Name =
                "lblStatusValue";

            lblStatusValue.Size =
                new Size(0, 38);

            lblStatusValue.TabIndex = 13;


            // =====================================================
            // BACK BUTTON
            // =====================================================

            btnBack.BackColor =
                Color.DarkSlateBlue;

            btnBack.Font = new Font(
                "Times New Roman",
                19.8000011F,
                FontStyle.Bold,
                GraphicsUnit.Point,
                0
            );

            btnBack.ForeColor =
                Color.White;

            btnBack.Location =
                new Point(454, 610);

            btnBack.Name =
                "btnBack";

            btnBack.Size =
                new Size(156, 53);

            btnBack.TabIndex = 7;

            btnBack.Text =
                "Back";

            btnBack.UseVisualStyleBackColor =
                false;


            // =====================================================
            // ProposalDetailsForm
            // =====================================================

            AutoScaleDimensions =
                new SizeF(8F, 20F);

            AutoScaleMode =
                AutoScaleMode.Font;

            BackgroundImage =
                (Image)resources.GetObject(
                    "$this.BackgroundImage"
                );

            BackgroundImageLayout =
                ImageLayout.Stretch;

            ClientSize =
                new Size(1332, 730);

            Controls.Add(panel1);

            Name =
                "ProposalDetailsForm";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "Proposal Details";

            WindowState =
                FormWindowState.Maximized;

            panel1.ResumeLayout(false);
            panel1.PerformLayout();

            ResumeLayout(false);
        }

        #endregion


        // ============================================================
        // CONTROLS
        // ============================================================

        private Panel panel1;

        private Label lblProject;
        private Label lblTitle;

        private Label lblSubmissionDate;
        private Label lblEstimatedCompletion;
        private Label lblProposalMessage;
        private Label lblProposedAmount;

        private Button btnBack;

        private Label lblStatus;

        private TextBox txtMessage;

        private Label lblAmountValue;
        private Label lblProjectValue;
        private Label lblStatusValue;
        private Label lblSubmissionValue;
        private Label lblEstimatedValue;
    }
}