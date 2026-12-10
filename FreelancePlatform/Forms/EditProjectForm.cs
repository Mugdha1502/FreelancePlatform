using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class EditProjectForm : Form
    {
        // -----------------------------------------
        // VARIABLES
        // -----------------------------------------
        private readonly int projectId;
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();

        private Button btnUpdate = null!;
        private Button btnCancel = null!;


        // =========================================
        // CONSTRUCTOR
        // =========================================
        public EditProjectForm(int projectId, int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.projectId = projectId;
            this.clientId = clientId;

            // Setup form controls
            SetupStatusComboBox();
            CreateButtons();

            // Load selected project's existing data
            LoadProjectDetails();
        }


        // =========================================
        // SETUP STATUS COMBOBOX
        // =========================================
        private void SetupStatusComboBox()
        {
            // Remove the blank values currently
            // present in Designer
            cmbStatus.Items.Clear();

            cmbStatus.Items.Add("Open");
            cmbStatus.Items.Add("Ongoing");
            cmbStatus.Items.Add("Completed");

            cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbStatus.SelectedIndex = 0;
        }


        // =========================================
        // CREATE UPDATE AND CANCEL BUTTONS
        // =========================================
        private void CreateButtons()
        {
            // -------------------------------------
            // UPDATE BUTTON
            // -------------------------------------
            btnUpdate = new Button();

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Update Project";

            btnUpdate.BackColor =
                Color.DarkSlateBlue;

            btnUpdate.ForeColor =
                Color.White;

            btnUpdate.Font =
                new Font(
                    "Times New Roman",
                    16,
                    FontStyle.Bold);

            btnUpdate.Size =
                new Size(190, 52);

            btnUpdate.Location =
                new Point(376, 585);

            btnUpdate.UseVisualStyleBackColor =
                false;

            btnUpdate.Click +=
                btnUpdate_Click;


            // -------------------------------------
            // CANCEL BUTTON
            // -------------------------------------
            btnCancel = new Button();

            btnCancel.Name = "btnCancel";
            btnCancel.Text = "Cancel";

            btnCancel.BackColor =
                Color.DarkSlateBlue;

            btnCancel.ForeColor =
                Color.White;

            btnCancel.Font =
                new Font(
                    "Times New Roman",
                    16,
                    FontStyle.Bold);

            btnCancel.Size =
                new Size(150, 52);

            btnCancel.Location =
                new Point(600, 585);

            btnCancel.UseVisualStyleBackColor =
                false;

            btnCancel.Click +=
                btnCancel_Click;


            // Add buttons to panel
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnCancel);
        }


        // =========================================
        // LOAD EXISTING PROJECT DETAILS
        // =========================================
        private void LoadProjectDetails()
        {
            try
            {
                DataRow? project =
                    clientService.GetProjectById(
                        projectId,
                        clientId);

                if (project == null)
                {
                    MessageBox.Show(
                        "Project could not be found.",
                        "Project Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }


                // ---------------------------------
                // PROJECT TITLE
                // ---------------------------------
                txtTitle.Text =
                    project["Title"]?.ToString() ?? "";


                // ---------------------------------
                // DESCRIPTION
                // ---------------------------------
                richtxtDescription.Text =
                    project["Description"]?.ToString() ?? "";


                // ---------------------------------
                // BUDGET
                // ---------------------------------
                if (project["Budget"] != DBNull.Value)
                {
                    decimal budget =
                        Convert.ToDecimal(
                            project["Budget"]);

                    textBox1.Text =
                        budget.ToString("0.00");
                }
                else
                {
                    textBox1.Text = "";
                }


                // ---------------------------------
                // DEADLINE
                // ---------------------------------
                if (project["Deadline"] != DBNull.Value)
                {
                    dtpDeadline.Value =
                        Convert.ToDateTime(
                            project["Deadline"]);
                }


                // ---------------------------------
                // STATUS
                // ---------------------------------
                string status =
                    project["Status"]?.ToString() ?? "Open";

                if (cmbStatus.Items.Contains(status))
                {
                    cmbStatus.SelectedItem =
                        status;
                }
                else
                {
                    cmbStatus.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load project details:\n" +
                    ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =========================================
        // UPDATE PROJECT BUTTON
        // =========================================
        private void btnUpdate_Click(
            object? sender,
            EventArgs e)
        {
            // -------------------------------------
            // TITLE VALIDATION
            // -------------------------------------
            string title =
                txtTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show(
                    "Please enter the project title.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTitle.Focus();
                return;
            }


            // -------------------------------------
            // DESCRIPTION VALIDATION
            // -------------------------------------
            string description =
                richtxtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show(
                    "Please enter the project description.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                richtxtDescription.Focus();
                return;
            }


            // -------------------------------------
            // BUDGET VALIDATION
            // -------------------------------------
            decimal budget;

            if (!decimal.TryParse(
                    textBox1.Text.Trim(),
                    out budget))
            {
                MessageBox.Show(
                    "Please enter a valid budget.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox1.Focus();
                textBox1.SelectAll();

                return;
            }

            if (budget <= 0)
            {
                MessageBox.Show(
                    "Budget must be greater than 0.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox1.Focus();
                textBox1.SelectAll();

                return;
            }


            // -------------------------------------
            // DEADLINE
            // -------------------------------------
            DateTime deadline =
                dtpDeadline.Value;


            // -------------------------------------
            // STATUS
            // -------------------------------------
            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a project status.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbStatus.Focus();
                return;
            }

            string status =
                cmbStatus.SelectedItem.ToString()!;


            // -------------------------------------
            // UPDATE DATABASE
            // -------------------------------------
            try
            {
                bool updated =
                    clientService.UpdateProject(
                        projectId,
                        clientId,
                        title,
                        description,
                        budget,
                        deadline,
                        status);


                if (updated)
                {
                    MessageBox.Show(
                        "Project updated successfully.",
                        "Project Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Tell MyProjectsForm that
                    // something was changed
                    DialogResult =
                        DialogResult.OK;

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Project could not be updated.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update project:\n" +
                    ex.Message,
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =========================================
        // CANCEL BUTTON
        // =========================================
        private void btnCancel_Click(
            object? sender,
            EventArgs e)
        {
            DialogResult =
                DialogResult.Cancel;

            Close();
        }
    }
}