using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientOngoingProjectForm : Form
    {
        // =====================================================
        // FIELDS
        // =====================================================

        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public ClientOngoingProjectForm(int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.clientId = clientId;

            // We created the DataGridView columns manually
            dgvOngoingProjects.AutoGenerateColumns = false;

            // Connect button events
            btnViewDetails.Click += btnViewDetails_Click;
            btnBack.Click += btnBack_Click;

            // Load ongoing projects
            LoadOngoingProjects();
        }


        // =====================================================
        // LOAD ONGOING PROJECTS
        // =====================================================

        private void LoadOngoingProjects()
        {
            try
            {
                DataTable projects =
                    clientService.GetClientOngoingProjects(
                        clientId
                    );

                dgvOngoingProjects.Rows.Clear();


                foreach (DataRow row in projects.Rows)
                {
                    int rowIndex =
                        dgvOngoingProjects.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvOngoingProjects.Rows[rowIndex];


                    // =========================================
                    // ASSIGNMENT ID - HIDDEN
                    // =========================================

                    gridRow.Cells["colAssignmentId"].Value =
                        row["AssignmentId"];


                    // =========================================
                    // PROJECT ID - HIDDEN
                    // =========================================

                    gridRow.Cells["colProjectId"].Value =
                        row["ProjectId"];


                    // =========================================
                    // PROJECT TITLE
                    // =========================================

                    gridRow.Cells["colTitle"].Value =
                        row["Title"] == DBNull.Value
                            ? "-"
                            : row["Title"].ToString();


                    // =========================================
                    // FREELANCER
                    // =========================================

                    gridRow.Cells["colFreelancer"].Value =
                        row["Freelancer"] == DBNull.Value
                            ? "-"
                            : row["Freelancer"].ToString();


                    // =========================================
                    // AGREED AMOUNT
                    // =========================================

                    if (row["AgreedAmount"] != DBNull.Value)
                    {
                        decimal amount =
                            Convert.ToDecimal(
                                row["AgreedAmount"]
                            );

                        gridRow.Cells["colAmount"].Value =
                            "₹" + amount.ToString("N2");
                    }
                    else
                    {
                        gridRow.Cells["colAmount"].Value =
                            "-";
                    }


                    // =========================================
                    // ASSIGNED DATE
                    // =========================================

                    if (row["AssignedDate"] != DBNull.Value)
                    {
                        DateTime assignedDate =
                            Convert.ToDateTime(
                                row["AssignedDate"]
                            );

                        gridRow.Cells["colAssignedDate"].Value =
                            assignedDate.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells["colAssignedDate"].Value =
                            "-";
                    }


                    // =========================================
                    // START DATE
                    // =========================================

                    if (row["StartDate"] != DBNull.Value)
                    {
                        DateTime startDate =
                            Convert.ToDateTime(
                                row["StartDate"]
                            );

                        gridRow.Cells["colStartDate"].Value =
                            startDate.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells["colStartDate"].Value =
                            "-";
                    }


                    // =========================================
                    // AGREED DEADLINE
                    // =========================================

                    if (row["AgreedDeadline"] != DBNull.Value)
                    {
                        DateTime deadline =
                            Convert.ToDateTime(
                                row["AgreedDeadline"]
                            );

                        gridRow.Cells["colDeadline"].Value =
                            deadline.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells["colDeadline"].Value =
                            "-";
                    }


                    // =========================================
                    // PROGRESS
                    // =========================================

                    if (row["Progress"] != DBNull.Value)
                    {
                        int progress =
                            Convert.ToInt32(
                                row["Progress"]
                            );

                        gridRow.Cells["colProgress"].Value =
                            progress + "%";
                    }
                    else
                    {
                        gridRow.Cells["colProgress"].Value =
                            "0%";
                    }


                    // =========================================
                    // STATUS
                    // =========================================

                    gridRow.Cells["colStatus"].Value =
                        row["Status"] == DBNull.Value
                            ? "Ongoing"
                            : row["Status"].ToString();
                }


                // Do not automatically select the first row
                dgvOngoingProjects.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load ongoing projects:\n" +
                    ex.Message,
                    "Ongoing Projects Error",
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
            if (dgvOngoingProjects.SelectedRows.Count == 0)
            {
                return null;
            }


            object? value =
                dgvOngoingProjects
                    .SelectedRows[0]
                    .Cells["colAssignmentId"]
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

        private void btnViewDetails_Click(
            object? sender,
            EventArgs e)
        {
            int? assignmentId =
                GetSelectedAssignmentId();


            if (!assignmentId.HasValue)
            {
                MessageBox.Show(
                    "Please select an ongoing project to view.",
                    "Select Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            // Temporary test.
            // We will replace this with the assignment
            // details form in the next step.
            MessageBox.Show(
                "Selected Assignment ID: " +
                assignmentId.Value,
                "Ongoing Project",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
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

        private void btnViewDetails_Click_1(
            object? sender,
            EventArgs e)
        {
            int? assignmentId =
                GetSelectedAssignmentId();

            if (!assignmentId.HasValue)
            {
                MessageBox.Show(
                    "Please select an ongoing project to view.",
                    "Select Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using ClientOngoingProjectDetailsForm form =
                new ClientOngoingProjectDetailsForm(
                    assignmentId.Value,
                    clientId
                );

            form.ShowDialog();
        }
    }
}