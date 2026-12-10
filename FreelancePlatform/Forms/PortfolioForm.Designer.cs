namespace FreelancePlatform.Forms
{
    partial class PortfolioForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PortfolioForm));
            pnlPortfolio = new Panel();
            btnBack = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            dgvPortfolio = new DataGridView();
            colPortfolioItemId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colProjectUrl = new DataGridViewTextBoxColumn();
            colCompletionDate = new DataGridViewTextBoxColumn();
            lblSubtitle = new Label();
            lblTitle = new Label();
            btnView = new Button();
            pnlPortfolio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPortfolio).BeginInit();
            SuspendLayout();
            // 
            // pnlPortfolio
            // 
            pnlPortfolio.BackColor = Color.Transparent;
            pnlPortfolio.Controls.Add(btnView);
            pnlPortfolio.Controls.Add(btnBack);
            pnlPortfolio.Controls.Add(btnDelete);
            pnlPortfolio.Controls.Add(btnEdit);
            pnlPortfolio.Controls.Add(btnAdd);
            pnlPortfolio.Controls.Add(dgvPortfolio);
            pnlPortfolio.Controls.Add(lblSubtitle);
            pnlPortfolio.Controls.Add(lblTitle);
            pnlPortfolio.Location = new Point(79, 33);
            pnlPortfolio.Name = "pnlPortfolio";
            pnlPortfolio.Size = new Size(1080, 664);
            pnlPortfolio.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkSlateBlue;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(897, 530);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 52);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back ";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkSlateBlue;
            btnDelete.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(703, 530);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(141, 52);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkSlateBlue;
            btnEdit.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(541, 530);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 52);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkSlateBlue;
            btnAdd.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(206, 530);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 52);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // dgvPortfolio
            // 
            dgvPortfolio.AllowUserToAddRows = false;
            dgvPortfolio.AllowUserToDeleteRows = false;
            dgvPortfolio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPortfolio.BackgroundColor = Color.Lavender;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPortfolio.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPortfolio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPortfolio.Columns.AddRange(new DataGridViewColumn[] { colPortfolioItemId, colTitle, colDescription, colProjectUrl, colCompletionDate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.DarkSlateBlue;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPortfolio.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPortfolio.GridColor = Color.White;
            dgvPortfolio.Location = new Point(132, 137);
            dgvPortfolio.MultiSelect = false;
            dgvPortfolio.Name = "dgvPortfolio";
            dgvPortfolio.ReadOnly = true;
            dgvPortfolio.RowHeadersWidth = 51;
            dgvPortfolio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPortfolio.Size = new Size(911, 364);
            dgvPortfolio.TabIndex = 2;
            dgvPortfolio.CellContentClick += dgvPortfolio_CellContentClick;
            // 
            // colPortfolioItemId
            // 
            colPortfolioItemId.HeaderText = "PortfolioI Item Id";
            colPortfolioItemId.MinimumWidth = 6;
            colPortfolioItemId.Name = "colPortfolioItemId";
            colPortfolioItemId.ReadOnly = true;
            colPortfolioItemId.Visible = false;
            // 
            // colTitle
            // 
            colTitle.HeaderText = "Project Title";
            colTitle.MinimumWidth = 6;
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "Description";
            colDescription.MinimumWidth = 6;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // colProjectUrl
            // 
            colProjectUrl.HeaderText = "Project URL";
            colProjectUrl.MinimumWidth = 6;
            colProjectUrl.Name = "colProjectUrl";
            colProjectUrl.ReadOnly = true;
            // 
            // colCompletionDate
            // 
            colCompletionDate.HeaderText = "Completion Date";
            colCompletionDate.MinimumWidth = 6;
            colCompletionDate.Name = "colCompletionDate";
            colCompletionDate.ReadOnly = true;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Navy;
            lblSubtitle.Location = new Point(265, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(597, 40);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage and showcase your previous work";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Navy;
            lblTitle.Location = new Point(418, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(253, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Portfolio";
            // 
            // btnView
            // 
            btnView.BackColor = Color.DarkSlateBlue;
            btnView.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold);
            btnView.ForeColor = Color.White;
            btnView.Location = new Point(376, 528);
            btnView.Name = "btnView";
            btnView.Size = new Size(94, 54);
            btnView.TabIndex = 7;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            // 
            // PortfolioForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1230, 741);
            Controls.Add(pnlPortfolio);
            Name = "PortfolioForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PortfolioForm";
            WindowState = FormWindowState.Maximized;
            pnlPortfolio.ResumeLayout(false);
            pnlPortfolio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPortfolio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPortfolio;
        private Label lblTitle;
        private Label lblSubtitle;
        private DataGridView dgvPortfolio;
        private DataGridViewTextBoxColumn colPortfolioItemId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colProjectUrl;
        private DataGridViewTextBoxColumn colCompletionDate;
        private Button btnBack;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private Button btnView;
    }
}