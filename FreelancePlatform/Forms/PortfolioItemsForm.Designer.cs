namespace FreelancePlatform.Forms
{
    partial class PortfolioItemsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PortfolioItemsForm));
            pnlPortfolioItem = new Panel();
            lblTitle = new Label();
            lblProjectTitle = new Label();
            txtTitle = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblProjectUrl = new Label();
            txtProjectUrl = new TextBox();
            lblCompletionDate = new Label();
            customDateTimePicker1 = new CustomDateTimePicker();
            btnSave = new Button();
            btnBack = new Button();
            pnlPortfolioItem.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPortfolioItem
            // 
            pnlPortfolioItem.BackColor = Color.Transparent;
            pnlPortfolioItem.Controls.Add(btnBack);
            pnlPortfolioItem.Controls.Add(btnSave);
            pnlPortfolioItem.Controls.Add(customDateTimePicker1);
            pnlPortfolioItem.Controls.Add(lblCompletionDate);
            pnlPortfolioItem.Controls.Add(txtProjectUrl);
            pnlPortfolioItem.Controls.Add(lblProjectUrl);
            pnlPortfolioItem.Controls.Add(txtDescription);
            pnlPortfolioItem.Controls.Add(lblDescription);
            pnlPortfolioItem.Controls.Add(txtTitle);
            pnlPortfolioItem.Controls.Add(lblProjectTitle);
            pnlPortfolioItem.Controls.Add(lblTitle);
            pnlPortfolioItem.ForeColor = Color.White;
            pnlPortfolioItem.Location = new Point(85, 32);
            pnlPortfolioItem.Name = "pnlPortfolioItem";
            pnlPortfolioItem.Size = new Size(1133, 627);
            pnlPortfolioItem.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(377, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(278, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Portfolio Item";
            // 
            // lblProjectTitle
            // 
            lblProjectTitle.AutoSize = true;
            lblProjectTitle.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            lblProjectTitle.ForeColor = Color.Navy;
            lblProjectTitle.Location = new Point(74, 83);
            lblProjectTitle.Name = "lblProjectTitle";
            lblProjectTitle.Size = new Size(215, 38);
            lblProjectTitle.TabIndex = 1;
            lblProjectTitle.Text = "Project Title :";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.DarkSlateBlue;
            txtTitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTitle.ForeColor = Color.White;
            txtTitle.Location = new Point(295, 85);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(611, 39);
            txtTitle.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            lblDescription.ForeColor = Color.Navy;
            lblDescription.Location = new Point(83, 145);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(204, 38);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description :";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.DarkSlateBlue;
            txtDescription.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(295, 147);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(611, 112);
            txtDescription.TabIndex = 4;
            // 
            // lblProjectUrl
            // 
            lblProjectUrl.AutoSize = true;
            lblProjectUrl.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            lblProjectUrl.ForeColor = Color.Navy;
            lblProjectUrl.Location = new Point(66, 282);
            lblProjectUrl.Name = "lblProjectUrl";
            lblProjectUrl.Size = new Size(221, 38);
            lblProjectUrl.TabIndex = 5;
            lblProjectUrl.Text = "Project URL :";
            // 
            // txtProjectUrl
            // 
            txtProjectUrl.BackColor = Color.DarkSlateBlue;
            txtProjectUrl.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtProjectUrl.ForeColor = Color.White;
            txtProjectUrl.Location = new Point(295, 281);
            txtProjectUrl.Name = "txtProjectUrl";
            txtProjectUrl.Size = new Size(611, 39);
            txtProjectUrl.TabIndex = 6;
            // 
            // lblCompletionDate
            // 
            lblCompletionDate.AutoSize = true;
            lblCompletionDate.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            lblCompletionDate.ForeColor = Color.Navy;
            lblCompletionDate.Location = new Point(3, 371);
            lblCompletionDate.Name = "lblCompletionDate";
            lblCompletionDate.Size = new Size(284, 38);
            lblCompletionDate.TabIndex = 7;
            lblCompletionDate.Text = "Completion Date :";
            // 
            // customDateTimePicker1
            // 
            customDateTimePicker1.BackColor = Color.DarkSlateBlue;
            customDateTimePicker1.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            customDateTimePicker1.ForeColor = Color.White;
            customDateTimePicker1.Location = new Point(295, 358);
            customDateTimePicker1.Name = "customDateTimePicker1";
            customDateTimePicker1.Size = new Size(611, 42);
            customDateTimePicker1.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkSlateBlue;
            btnSave.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(400, 445);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(119, 52);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(606, 445);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(111, 52);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // PortfolioItemsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1261, 729);
            Controls.Add(pnlPortfolioItem);
            Name = "PortfolioItemsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PortfolioItemsForm";
            WindowState = FormWindowState.Maximized;
            pnlPortfolioItem.ResumeLayout(false);
            pnlPortfolioItem.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPortfolioItem;
        private TextBox txtDescription;
        private Label lblDescription;
        private TextBox txtTitle;
        private Label lblProjectTitle;
        private Label lblTitle;
        private Button btnSave;
        private CustomDateTimePicker customDateTimePicker1;
        private Label lblCompletionDate;
        private TextBox txtProjectUrl;
        private Label lblProjectUrl;
        private Button btnBack;
    }
}