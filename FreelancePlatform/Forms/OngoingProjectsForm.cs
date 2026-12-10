using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class OngoingProjectsForm : Form
    {
        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();

        public OngoingProjectsForm(int freelancerId)
        {
            InitializeComponent();

            this.freelancerId = freelancerId;

            FormStyleHelper.ApplyStyle(this);

            // Connect buttons
            btnViewDetails.Click += btnViewDetails_Click;
            btnBack.Click += btnBack_Click;

            LoadOngoingProjects();
        }

        // ============================================================
        // LOAD ONGOING PROJECTS
        // ============================================================
        private void LoadOngoingProjects()
        {
            try
            {
                dgvOngoingProjects.Rows.Clear();

                DataTable projects =
                    freelancerService.GetOngoingProjects(
                        freelancerId
                    );

                foreach (DataRow row in projects.Rows)
                {
                    int rowIndex =
                        dgvOngoingProjects.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvOngoingProjects.Rows[rowIndex];

                    // Hidden ProjectId
                    gridRow.Cells["colProjectId"].Value =
                        row["ProjectId"];

                    // Project Title
                    gridRow.Cells["colTitle"].Value =
                        row["Title"];

                    // Client
                    gridRow.Cells["colClient"].Value =
                        row["ClientName"];

                    // Agreed Amount
                    gridRow.Cells["colBudget"].Value =
                        Convert.ToDecimal(
                            row["AgreedAmount"]
                        ).ToString("₹ #,##0.00");

                    // Start Date
                    gridRow.Cells["colStartDate"].Value =
                        Convert.ToDateTime(
                            row["StartDate"]
                        ).ToString("dd MMM yyyy");

                    // Deadline
                    gridRow.Cells["colDeadline"].Value =
                        Convert.ToDateTime(
                            row["AgreedDeadline"]
                        ).ToString("dd MMM yyyy");

                    // Status
                    gridRow.Cells["colStatus"].Value =
                        row["Status"];
                }

                dgvOngoingProjects.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load ongoing projects:\n" +
                    ex.Message,
                    "Ongoing Projects",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ============================================================
        // VIEW PROJECT DETAILS
        // ============================================================
        private void btnViewDetails_Click(
            object? sender,
            EventArgs e)
        {
            if (dgvOngoingProjects.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an ongoing project first.",
                    "Ongoing Projects",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            try
            {
                int projectId =
                    Convert.ToInt32(
                        dgvOngoingProjects
                        .SelectedRows[0]
                        .Cells["colProjectId"]
                        .Value
                    );

                using FreelancerOngoingProjectDetailsForm form =
                    new FreelancerOngoingProjectDetailsForm(
                        projectId,
                        freelancerId
                    );

                form.ShowDialog();

                // Refresh after progress/completion changes
                LoadOngoingProjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open project details:\n" +
                    ex.Message,
                    "Project Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ============================================================
        // BACK
        // ============================================================
        private void btnBack_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}