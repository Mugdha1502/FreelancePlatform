using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ReceivedProposalsForm : Form
    {
        // ============================================
        // FIELDS
        // ============================================

        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();


        // ============================================
        // CONSTRUCTOR
        // ============================================

        public ReceivedProposalsForm(int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.clientId = clientId;

            // Grid settings
            dgvProposals.ReadOnly = true;
            dgvProposals.AllowUserToAddRows = false;
            dgvProposals.AllowUserToDeleteRows = false;
            dgvProposals.MultiSelect = false;

            dgvProposals.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProposals.RowHeadersVisible = false;

            dgvProposals.ClearSelection();
        }


        // ============================================
        // FORM LOAD
        // ============================================

        private void ReceivedProposalsForm_Load(
            object? sender,
            EventArgs e)
        {
            LoadProjects();
        }


        // ============================================
        // LOAD CLIENT PROJECTS
        // ============================================

        private void LoadProjects()
        {
            try
            {
                DataTable projects =
                    clientService
                    .GetClientProjectsForFilter(clientId);


                // Add All Projects option
                DataRow allProjectsRow =
                    projects.NewRow();

                allProjectsRow["ProjectId"] = 0;
                allProjectsRow["Title"] = "All Projects";

                projects.Rows.InsertAt(
                    allProjectsRow,
                    0
                );


                // Bind ComboBox
                cmbProjects.DataSource = projects;
                cmbProjects.DisplayMember = "Title";
                cmbProjects.ValueMember = "ProjectId";

                cmbProjects.SelectedIndex = 0;

                LoadProposals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load projects:\n" +
                    ex.Message,
                    "Projects Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ============================================
        // PROJECT FILTER CHANGED
        // ============================================

        private void cmbProjects_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (cmbProjects.SelectedValue == null)
            {
                return;
            }

            LoadProposals();
        }


        // ============================================
        // LOAD PROPOSALS
        // ============================================

        private void LoadProposals()
        {
            try
            {
                DataTable proposals;

                int selectedProjectId = 0;


                // Get selected project
                if (cmbProjects.SelectedValue != null)
                {
                    int.TryParse(
                        cmbProjects.SelectedValue.ToString(),
                        out selectedProjectId
                    );
                }


                // All projects
                if (selectedProjectId == 0)
                {
                    proposals =
                        clientService
                        .GetClientProposals(clientId);
                }

                // Selected project
                else
                {
                    proposals =
                        clientService
                        .GetProposalsByProject(
                            clientId,
                            selectedProjectId
                        );
                }


                // Clear old rows
                dgvProposals.Rows.Clear();


                // ====================================
                // ADD ROWS
                // ====================================

                foreach (DataRow row in proposals.Rows)
                {
                    int rowIndex =
                        dgvProposals.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvProposals.Rows[rowIndex];


                    // Proposal ID
                    gridRow.Cells[
                        "colProposalId"
                    ].Value =
                        row["ProposalId"];


                    // Project ID
                    gridRow.Cells[
                        "colProjectId"
                    ].Value =
                        row["ProjectId"];


                    // Freelancer ID
                    if (proposals.Columns.Contains(
                        "FreelancerId"))
                    {
                        gridRow.Cells[
                            "colFreelancerId"
                        ].Value =
                            row["FreelancerId"];
                    }


                    // Project
                    gridRow.Cells[
                        "colProject"
                    ].Value =
                        row["Project"] != DBNull.Value
                            ? row["Project"].ToString()
                            : "";


                    // Freelancer
                    gridRow.Cells[
                        "colFreelancer"
                    ].Value =
                        row["Freelancer"] != DBNull.Value
                            ? row["Freelancer"].ToString()
                            : "";


                    // Proposed Amount
                    if (row["ProposedAmount"] !=
                        DBNull.Value)
                    {
                        decimal amount =
                            Convert.ToDecimal(
                                row["ProposedAmount"]
                            );

                        gridRow.Cells[
                            "colAmount"
                        ].Value =
                            amount.ToString(
                                "₹ #,##0.00"
                            );
                    }
                    else
                    {
                        gridRow.Cells[
                            "colAmount"
                        ].Value = "";
                    }


                    // Estimated Completion Date
                    if (row[
                        "EstimatedCompletionDate"
                        ] != DBNull.Value)
                    {
                        DateTime completionDate =
                            Convert.ToDateTime(
                                row[
                                    "EstimatedCompletionDate"
                                ]
                            );

                        gridRow.Cells[
                            "colCompletion"
                        ].Value =
                            completionDate.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells[
                            "colCompletion"
                        ].Value = "";
                    }


                    // Status
                    string status =
                        row["Status"] != DBNull.Value
                            ? row["Status"].ToString() ?? ""
                            : "";

                    if (string.IsNullOrWhiteSpace(status))
                    {
                        status = "Pending";
                    }

                    gridRow.Cells[
                        "colStatus"
                    ].Value = status;
                }


                // No automatic selected row
                dgvProposals.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load proposals:\n" +
                    ex.Message,
                    "Proposal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ============================================
        // GRID CELL CLICK
        // ============================================

        private void dgvProposals_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            dgvProposals.ClearSelection();

            dgvProposals.Rows[
                e.RowIndex
            ].Selected = true;
        }


        // ============================================
        // GET SELECTED PROPOSAL ID
        // ============================================

        private int GetSelectedProposalId()
        {
            if (dgvProposals.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a proposal first.",
                    "No Proposal Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return 0;
            }


            object? value =
                dgvProposals.SelectedRows[0]
                .Cells["colProposalId"]
                .Value;


            if (value == null ||
                value == DBNull.Value)
            {
                MessageBox.Show(
                    "Unable to identify the selected proposal.",
                    "Proposal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return 0;
            }


            return Convert.ToInt32(value);
        }


        // ============================================
        // VIEW PROPOSAL DETAILS
        // ============================================

        private void btnViewProposalDetails_Click(
       object? sender,
       EventArgs e)
        {
            int proposalId =
                GetSelectedProposalId();

            if (proposalId == 0)
            {
                return;
            }

            try
            {
                using ProposalDetailsForm detailsForm =
                    new ProposalDetailsForm(
                        proposalId,
                        clientId
                    );

                detailsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open proposal details:\n" +
                    ex.Message,
                    "Proposal Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ============================================
        // ACCEPT PROPOSAL
        // ============================================

        private void btnAccept_Click(
            object? sender,
            EventArgs e)
        {
            int proposalId =
                GetSelectedProposalId();


            if (proposalId == 0)
            {
                return;
            }


            string status =
                dgvProposals.SelectedRows[0]
                .Cells["colStatus"]
                .Value?
                .ToString() ?? "";


            // Only Pending can be accepted
            if (!status.Equals(
                "Pending",
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Only pending proposals can be accepted.",
                    "Accept Proposal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }


            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to accept this proposal?\n\n" +
                    "The project will become ongoing and other pending " +
                    "proposals for this project will be rejected.",
                    "Accept Proposal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );


            if (result != DialogResult.Yes)
            {
                return;
            }


            try
            {
                bool accepted =
                    clientService.AcceptProposal(
                        proposalId,
                        clientId
                    );


                if (accepted)
                {
                    MessageBox.Show(
                        "Proposal accepted successfully.",
                        "Proposal Accepted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );


                    // Refresh
                    LoadProposals();
                }
                else
                {
                    MessageBox.Show(
                        "The proposal could not be accepted.\n\n" +
                        "It may already have been accepted or rejected, " +
                        "or the project may already have an assignment.",
                        "Accept Proposal",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to accept proposal:\n" +
                    ex.Message,
                    "Accept Proposal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ============================================
        // REJECT PROPOSAL
        // ============================================

        private void btnReject_Click(
            object? sender,
            EventArgs e)
        {
            int proposalId =
                GetSelectedProposalId();


            if (proposalId == 0)
            {
                return;
            }


            string status =
                dgvProposals.SelectedRows[0]
                .Cells["colStatus"]
                .Value?
                .ToString() ?? "";


            // Only Pending proposals can be rejected
            if (!status.Equals(
                "Pending",
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Only pending proposals can be rejected.",
                    "Reject Proposal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }


            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to reject this proposal?",
                    "Reject Proposal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );


            if (result != DialogResult.Yes)
            {
                return;
            }


            try
            {
                bool rejected =
                    clientService.RejectProposal(
                        proposalId,
                        clientId
                    );


                if (rejected)
                {
                    MessageBox.Show(
                        "Proposal rejected successfully.",
                        "Proposal Rejected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );


                    // Refresh
                    LoadProposals();
                }
                else
                {
                    MessageBox.Show(
                        "The proposal could not be rejected.\n\n" +
                        "It may no longer be pending.",
                        "Reject Proposal",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to reject proposal:\n" +
                    ex.Message,
                    "Reject Proposal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ============================================
        // BACK
        // ============================================

        private void btnBack_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}