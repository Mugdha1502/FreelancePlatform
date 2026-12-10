namespace FreelancePlatform.Forms
{
    partial class SubmitProposalForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SubmitProposalForm));
            panel1 = new Panel();
            rtbProposalMessage = new RichTextBox();
            txtProposedAmount = new TextBox();
            lblBudgetValue = new Label();
            lblProjectValue = new Label();
            btnBack = new Button();
            btnsubmit = new Button();
            lblEstimatedCompletion = new Label();
            lblProposalMessage = new Label();
            lblProposedAmount = new Label();
            lblBudget = new Label();
            lblProject = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            customDateTimePicker1 = new CustomDateTimePicker();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(customDateTimePicker1);
            panel1.Controls.Add(rtbProposalMessage);
            panel1.Controls.Add(txtProposedAmount);
            panel1.Controls.Add(lblBudgetValue);
            panel1.Controls.Add(lblProjectValue);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnsubmit);
            panel1.Controls.Add(lblEstimatedCompletion);
            panel1.Controls.Add(lblProposalMessage);
            panel1.Controls.Add(lblProposedAmount);
            panel1.Controls.Add(lblBudget);
            panel1.Controls.Add(lblProject);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            panel1.ForeColor = Color.Navy;
            panel1.Location = new Point(106, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(982, 676);
            panel1.TabIndex = 0;
            // 
            // rtbProposalMessage
            // 
            rtbProposalMessage.BackColor = Color.DarkSlateBlue;
            rtbProposalMessage.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            rtbProposalMessage.ForeColor = Color.White;
            rtbProposalMessage.Location = new Point(383, 370);
            rtbProposalMessage.Name = "rtbProposalMessage";
            rtbProposalMessage.Size = new Size(407, 100);
            rtbProposalMessage.TabIndex = 12;
            rtbProposalMessage.Text = "";
            // 
            // txtProposedAmount
            // 
            txtProposedAmount.BackColor = Color.DarkSlateBlue;
            txtProposedAmount.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            txtProposedAmount.ForeColor = Color.White;
            txtProposedAmount.Location = new Point(383, 302);
            txtProposedAmount.Name = "txtProposedAmount";
            txtProposedAmount.Size = new Size(407, 42);
            txtProposedAmount.TabIndex = 11;
            // 
            // lblBudgetValue
            // 
            lblBudgetValue.AutoSize = true;
            lblBudgetValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblBudgetValue.Location = new Point(372, 231);
            lblBudgetValue.Name = "lblBudgetValue";
            lblBudgetValue.Size = new Size(0, 35);
            lblBudgetValue.TabIndex = 10;
            // 
            // lblProjectValue
            // 
            lblProjectValue.AutoSize = true;
            lblProjectValue.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            lblProjectValue.Location = new Point(383, 149);
            lblProjectValue.Name = "lblProjectValue";
            lblProjectValue.Size = new Size(0, 35);
            lblProjectValue.TabIndex = 9;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(658, 599);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(132, 45);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnsubmit
            // 
            btnsubmit.BackColor = Color.DarkSlateBlue;
            btnsubmit.ForeColor = Color.White;
            btnsubmit.Location = new Point(365, 596);
            btnsubmit.Name = "btnsubmit";
            btnsubmit.Size = new Size(268, 48);
            btnsubmit.TabIndex = 7;
            btnsubmit.Text = "Submit Proposal";
            btnsubmit.UseVisualStyleBackColor = false;
            // 
            // lblEstimatedCompletion
            // 
            lblEstimatedCompletion.AutoSize = true;
            lblEstimatedCompletion.Location = new Point(14, 494);
            lblEstimatedCompletion.Name = "lblEstimatedCompletion";
            lblEstimatedCompletion.Size = new Size(363, 38);
            lblEstimatedCompletion.TabIndex = 6;
            lblEstimatedCompletion.Text = "Estimated Completion :";
            // 
            // lblProposalMessage
            // 
            lblProposalMessage.AutoSize = true;
            lblProposalMessage.Location = new Point(71, 371);
            lblProposalMessage.Name = "lblProposalMessage";
            lblProposalMessage.Size = new Size(295, 38);
            lblProposalMessage.TabIndex = 5;
            lblProposalMessage.Text = "Proposal Message :";
            // 
            // lblProposedAmount
            // 
            lblProposedAmount.AutoSize = true;
            lblProposedAmount.Location = new Point(68, 306);
            lblProposedAmount.Name = "lblProposedAmount";
            lblProposedAmount.Size = new Size(298, 38);
            lblProposedAmount.TabIndex = 4;
            lblProposedAmount.Text = "Proposed Amount :";
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.Location = new Point(225, 231);
            lblBudget.Name = "lblBudget";
            lblBudget.Size = new Size(141, 38);
            lblBudget.TabIndex = 3;
            lblBudget.Text = "Budget :";
            // 
            // lblProject
            // 
            lblProject.AutoSize = true;
            lblProject.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            lblProject.Location = new Point(225, 149);
            lblProject.Name = "lblProject";
            lblProject.Size = new Size(141, 38);
            lblProject.TabIndex = 2;
            lblProject.Text = "Project :";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(297, 72);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(380, 33);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Send your proposal to the Client";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(336, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(323, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Submit Proposal";
            // 
            // customDateTimePicker1
            // 
            customDateTimePicker1.BackColor = Color.DarkSlateBlue;
            customDateTimePicker1.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            customDateTimePicker1.ForeColor = Color.White;
            customDateTimePicker1.Location = new Point(383, 494);
            customDateTimePicker1.Name = "customDateTimePicker1";
            customDateTimePicker1.Size = new Size(407, 42);
            customDateTimePicker1.TabIndex = 13;
            // 
            // SubmitProposalForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1207, 733);
            Controls.Add(panel1);
            Name = "SubmitProposalForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SubmitProposalForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblProject;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label lblEstimatedCompletion;
        private Label lblProposalMessage;
        private Label lblProposedAmount;
        private Label lblBudget;
        private RichTextBox rtbProposalMessage;
        private TextBox txtProposedAmount;
        private Label lblBudgetValue;
        private Label lblProjectValue;
        private Button btnBack;
        private Button btnsubmit;
        private CustomDateTimePicker customDateTimePicker1;
    }
}