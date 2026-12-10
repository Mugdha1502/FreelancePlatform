namespace FreelancePlatform.Forms
{
    partial class MyProjectsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyProjectsForm));
            panel1 = new Panel();
            btnBack = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnViewDetails = new Button();
            dgvProjects = new DataGridView();
            btnCompleted = new Button();
            btnOngoing = new Button();
            btnOpen = new Button();
            btnAll = new Button();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjects).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnViewDetails);
            panel1.Controls.Add(dgvProjects);
            panel1.Controls.Add(btnCompleted);
            panel1.Controls.Add(btnOngoing);
            panel1.Controls.Add(btnOpen);
            panel1.Controls.Add(btnAll);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(206, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(957, 675);
            panel1.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(700, 523);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 51);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkSlateBlue;
            btnDelete.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(534, 523);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(123, 52);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete Project";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkSlateBlue;
            btnEdit.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(378, 523);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 52);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit Projects";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.DarkSlateBlue;
            btnViewDetails.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(128, 523);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(207, 52);
            btnViewDetails.TabIndex = 7;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // dgvProjects
            // 
            dgvProjects.AllowUserToAddRows = false;
            dgvProjects.AllowUserToDeleteRows = false;
            dgvProjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProjects.BackgroundColor = Color.Lavender;
            dgvProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProjects.Location = new Point(128, 236);
            dgvProjects.MultiSelect = false;
            dgvProjects.Name = "dgvProjects";
            dgvProjects.ReadOnly = true;
            dgvProjects.RowHeadersVisible = false;
            dgvProjects.RowHeadersWidth = 51;
            dgvProjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProjects.Size = new Size(750, 240);
            dgvProjects.TabIndex = 6;
            // 
            // btnCompleted
            // 
            btnCompleted.BackColor = Color.DarkSlateBlue;
            btnCompleted.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            btnCompleted.ForeColor = Color.White;
            btnCompleted.Location = new Point(665, 154);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(213, 47);
            btnCompleted.TabIndex = 5;
            btnCompleted.Text = "Completed";
            btnCompleted.UseVisualStyleBackColor = false;
            btnCompleted.Click += btnCompleted_Click;
            // 
            // btnOngoing
            // 
            btnOngoing.BackColor = Color.DarkSlateBlue;
            btnOngoing.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            btnOngoing.ForeColor = Color.White;
            btnOngoing.Location = new Point(484, 154);
            btnOngoing.Name = "btnOngoing";
            btnOngoing.Size = new Size(144, 47);
            btnOngoing.TabIndex = 4;
            btnOngoing.Text = "Ongoing";
            btnOngoing.UseVisualStyleBackColor = false;
            btnOngoing.Click += btnOngoing_Click;
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.DarkSlateBlue;
            btnOpen.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            btnOpen.ForeColor = Color.White;
            btnOpen.Location = new Point(316, 154);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(124, 48);
            btnOpen.TabIndex = 3;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnAll
            // 
            btnAll.BackColor = Color.DarkSlateBlue;
            btnAll.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAll.ForeColor = Color.White;
            btnAll.Location = new Point(128, 155);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(124, 47);
            btnAll.TabIndex = 2;
            btnAll.Text = "All";
            btnAll.UseVisualStyleBackColor = false;
            btnAll.Click += btnAll_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(264, 86);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(364, 35);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage your posted projects";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(331, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(239, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Projects";
            // 
            // MyProjectsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1306, 699);
            Controls.Add(panel1);
            Name = "MyProjectsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Projects";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjects).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnCompleted;
        private Button btnOngoing;
        private Button btnOpen;
        private Button btnAll;
        private Label lblSubtitle;
        private Label lblTitle;
        private DataGridView dgvProjects;
        private Button btnBack;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnViewDetails;
    }
}