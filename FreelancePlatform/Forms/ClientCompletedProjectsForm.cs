using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientCompletedProjectsForm : Form
    {
        private readonly int clientId;
        private readonly ClientService clientService =
            new ClientService();

        public ClientCompletedProjectsForm(int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.clientId = clientId;

            dgvCompletedProjects.AutoGenerateColumns = false;

            btn.Click += btn_Click;
            btnBack.Click += btnBack_Click;

            LoadCompletedProjects();
        }

        // =====================================================
        // LOAD COMPLETED PROJECTS
        // =====================================================
        private void LoadCompletedProjects()
        {
            try
            {
                DataTable projects =
                    clientService.GetClientCompletedProjects(clientId);

                dgvCompletedProjects.Rows.Clear();

                foreach (DataRow row in projects.Rows)
                {
                    int rowIndex =
                        dgvCompletedProjects.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvCompletedProjects.Rows[rowIndex];

                    gridRow.Cells["colAssignedId"].Value =
                        row["AssignmentId"];

                    gridRow.Cells["colProjectId"].Value =
                        row["ProjectId"];

                    gridRow.Cells["colTitle"].Value =
                        row["Title"] == DBNull.Value
                            ? "-"
                            : row["Title"].ToString();

                    gridRow.Cells["colFreelancer"].Value =
                        row["Freelancer"] == DBNull.Value
                            ? "-"
                            : row["Freelancer"].ToString();

                    if (row["AgreedAmount"] != DBNull.Value)
                    {
                        decimal amount =
                            Convert.ToDecimal(
                                row["AgreedAmount"]);

                        gridRow.Cells["colAmount"].Value =
                            "₹" + amount.ToString("N2");
                    }
                    else
                    {
                        gridRow.Cells["colAmount"].Value = "-";
                    }

                    if (row["StartDate"] != DBNull.Value)
                    {
                        DateTime startDate =
                            Convert.ToDateTime(
                                row["StartDate"]);

                        gridRow.Cells["colStartDate"].Value =
                            startDate.ToString("dd MMM yyyy");
                    }
                    else
                    {
                        gridRow.Cells["colStartDate"].Value = "-";
                    }

                    if (row["CompletionDate"] != DBNull.Value)
                    {
                        DateTime completionDate =
                            Convert.ToDateTime(
                                row["CompletionDate"]);

                        gridRow.Cells["colCompletionDate"].Value =
                            completionDate.ToString("dd MMM yyyy");
                    }
                    else
                    {
                        gridRow.Cells["colCompletionDate"].Value = "-";
                    }

                    gridRow.Cells["colStatus"].Value =
                        row["Status"] == DBNull.Value
                            ? "Completed"
                            : row["Status"].ToString();
                }

                dgvCompletedProjects.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load completed projects:\n" +
                    ex.Message,
                    "Completed Projects Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // GET SELECTED ASSIGNMENT ID
        // =====================================================
        private int? GetSelectedAssignmentId()
        {
            if (dgvCompletedProjects.SelectedRows.Count == 0)
            {
                return null;
            }

            object? value =
                dgvCompletedProjects
                    .SelectedRows[0]
                    .Cells["colAssignedId"]
                    .Value;

            if (value == null ||
                value == DBNull.Value)
            {
                return null;
            }

            if (int.TryParse(
                value.ToString(),
                out int assignmentId))
            {
                return assignmentId;
            }

            return null;
        }

        // =====================================================
        // VIEW DETAILS
        // =====================================================
        private void btn_Click(
            object? sender,
            EventArgs e)
        {
            int? assignmentId =
                GetSelectedAssignmentId();

            if (!assignmentId.HasValue)
            {
                MessageBox.Show(
                    "Please select a completed project.",
                    "Select Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using ClientCompletedProjectDetailsForm form =
                new ClientCompletedProjectDetailsForm(
                    assignmentId.Value,
                    clientId
                );

            form.ShowDialog();

            LoadCompletedProjects();
        }

        // =====================================================
        // BACK
        // =====================================================
        private void btnBack_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}