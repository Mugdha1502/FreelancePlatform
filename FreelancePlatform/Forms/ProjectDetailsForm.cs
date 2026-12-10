using System;
using System.Data;
using System.Windows.Forms;
using FreelancePlatform.Services;

namespace FreelancePlatform.Forms
{
    public partial class ProjectDetailsForm : Form
    {
        // -----------------------------------------
        // VARIABLES
        // -----------------------------------------
        private readonly int projectId;
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();


        // =========================================
        // CONSTRUCTOR
        // =========================================
        public ProjectDetailsForm(int projectId, int clientId)
        {
            InitializeComponent();

            this.projectId = projectId;
            this.clientId = clientId;

            // Connect Back button
            btnBack.Click += btnBack_Click;

            // Load selected project
            LoadProjectDetails();
        }


        // =========================================
        // LOAD PROJECT DETAILS
        // =========================================
        private void LoadProjectDetails()
        {
            try
            {
                DataRow? project =
                    clientService.GetProjectById(
                        projectId,
                        clientId);

                // ---------------------------------
                // PROJECT NOT FOUND
                // ---------------------------------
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
                lblProjectTitle.Text =
                    project["Title"]?.ToString() ?? "";


                // ---------------------------------
                // DESCRIPTION
                // ---------------------------------
                lblDescription.Text =
                    project["Description"]?.ToString() ?? "";


                // ---------------------------------
                // BUDGET
                // ---------------------------------
                if (project["Budget"] != DBNull.Value)
                {
                    decimal budget =
                        Convert.ToDecimal(
                            project["Budget"]);

                    lblBudget.Text =
                        budget.ToString("₹ #,##0.00");
                }
                else
                {
                    lblBudget.Text =
                        "Not available";
                }


                // ---------------------------------
                // DEADLINE
                // ---------------------------------
                if (project["Deadline"] != DBNull.Value)
                {
                    DateTime deadline =
                        Convert.ToDateTime(
                            project["Deadline"]);

                    lblDeadline.Text =
                        deadline.ToString(
                            "dd MMM yyyy");
                }
                else
                {
                    lblDeadline.Text =
                        "Not available";
                }


                // ---------------------------------
                // STATUS
                // ---------------------------------
                label12.Text =
                    project["Status"]?.ToString()
                    ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load project details:\n"
                    + ex.Message,
                    "Project Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =========================================
        // BACK BUTTON
        // =========================================
        private void btnBack_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }


        // =========================================
        // SUBTITLE CLICK
        // =========================================
        private void lblSubtitle_Click(
            object sender,
            EventArgs e)
        {
            // No action required
        }
    }
}