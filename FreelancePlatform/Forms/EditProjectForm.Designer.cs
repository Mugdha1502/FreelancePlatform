namespace FreelancePlatform.Forms
{
    partial class EditProjectForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditProjectForm));
            panel1 = new Panel();
            cmbStatus = new ComboBox();
            dtpDeadline = new CustomDateTimePicker();
            textBox1 = new TextBox();
            richtxtDescription = new RichTextBox();
            txtTitle = new TextBox();
            label5 = new Label();
            lblDeadline = new Label();
            label3 = new Label();
            label2 = new Label();
            lblProjectTitle = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(cmbStatus);
            panel1.Controls.Add(dtpDeadline);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(richtxtDescription);
            panel1.Controls.Add(txtTitle);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lblDeadline);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblProjectTitle);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(186, 22);
            panel1.Name = "panel1";
            panel1.Size = new Size(1038, 685);
            panel1.TabIndex = 0;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.DarkSlateBlue;
            cmbStatus.Font = new Font("Times New Roman", 16.2F);
            cmbStatus.ForeColor = Color.White;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Select", "Open", "", "Ongoing", "", "Completed" });
            cmbStatus.Location = new Point(376, 504);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(462, 39);
            cmbStatus.TabIndex = 11;
           
            // 
            // dtpDeadline
            // 
            dtpDeadline.BackColor = Color.DarkSlateBlue;
            dtpDeadline.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            dtpDeadline.ForeColor = Color.White;
            dtpDeadline.Location = new Point(376, 415);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(459, 42);
            dtpDeadline.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.DarkSlateBlue;
            textBox1.Font = new Font("Times New Roman", 16.2F);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(376, 330);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(459, 39);
            textBox1.TabIndex = 9;
            // 
            // richtxtDescription
            // 
            richtxtDescription.BackColor = Color.DarkSlateBlue;
            richtxtDescription.Font = new Font("Times New Roman", 16.2F);
            richtxtDescription.ForeColor = Color.White;
            richtxtDescription.Location = new Point(376, 242);
            richtxtDescription.Name = "richtxtDescription";
            richtxtDescription.Size = new Size(458, 63);
            richtxtDescription.TabIndex = 8;
            richtxtDescription.Text = "";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.DarkSlateBlue;
            txtTitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitle.ForeColor = Color.White;
            txtTitle.Location = new Point(376, 157);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(459, 39);
            txtTitle.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(200, 504);
            label5.Name = "label5";
            label5.Size = new Size(136, 38);
            label5.TabIndex = 6;
            label5.Text = " Status :";
            // 
            // lblDeadline
            // 
            lblDeadline.AutoSize = true;
            lblDeadline.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            lblDeadline.ForeColor = Color.Navy;
            lblDeadline.Location = new Point(175, 419);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(165, 38);
            lblDeadline.TabIndex = 5;
            lblDeadline.Text = "Deadline :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(195, 327);
            label3.Name = "label3";
            label3.Size = new Size(141, 38);
            label3.TabIndex = 4;
            label3.Text = "Budget :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(136, 239);
            label2.Name = "label2";
            label2.Size = new Size(204, 38);
            label2.TabIndex = 3;
            label2.Text = "Description :";
            // 
            // lblProjectTitle
            // 
            lblProjectTitle.AutoSize = true;
            lblProjectTitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProjectTitle.ForeColor = Color.Navy;
            lblProjectTitle.Location = new Point(125, 154);
            lblProjectTitle.Name = "lblProjectTitle";
            lblProjectTitle.Size = new Size(215, 38);
            lblProjectTitle.TabIndex = 2;
            lblProjectTitle.Text = "Project Title :";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(328, 89);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(322, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Update the project details below.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(376, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(238, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Edit Project";
            // 
            // EditProjectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1324, 751);
            Controls.Add(panel1);
            Name = "EditProjectForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditProjectForm";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

     

        #endregion

        private Panel panel1;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label label5;
        private Label lblDeadline;
        private Label label3;
        private Label label2;
        private Label lblProjectTitle;
        private TextBox textBox1;
        private RichTextBox richtxtDescription;
        private TextBox txtTitle;
        private ComboBox cmbStatus;
        private CustomDateTimePicker dtpDeadline;
    }
}