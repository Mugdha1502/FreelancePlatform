using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class MyProposalForm : Form
    {
        // ============================================
        // FIELDS
        // ============================================

        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // ============================================
        // CONSTRUCTOR
        // ============================================

        public MyProposalForm(int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.freelancerId = freelancerId;

            // Prevent blank extra row
            dgvProposals.AllowUserToAddRows = false;

            // Select complete row
            dgvProposals.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProposals.MultiSelect = false;
            dgvProposals.ReadOnly = true;

            // Allow custom header colors
            dgvProposals.EnableHeadersVisualStyles = false;

            // Connect button events
            btnViewDetails.Click += btnViewDetails_Click;
            btnBack.Click += btnBack_Click;

            // Load proposals when form opens
            LoadProposals();
        }


        // ============================================
        // LOAD PROPOSALS
        // ============================================

        private void LoadProposals()
        {
            try
            {
                // Get proposals of logged-in freelancer
                DataTable proposals =
                    freelancerService.GetMyProposals(
                        freelancerId
                    );

                // Clear previous rows
                dgvProposals.Rows.Clear();


                // ====================================
                // ADD EACH PROPOSAL TO DATAGRIDVIEW
                // ====================================

                foreach (DataRow row in proposals.Rows)
                {
                    int rowIndex =
                        dgvProposals.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvProposals.Rows[rowIndex];


                    // --------------------------------
                    // Proposal ID
                    // Hidden DataGridView column
                    // --------------------------------

                    if (row["ProposalId"] != DBNull.Value)
                    {
                        gridRow.Cells[
                            "colProposalId"
                        ].Value =
                            row["ProposalId"];
                    }


                    // --------------------------------
                    // Project ID
                    // Keep internally inside row.Tag
                    // --------------------------------

                    if (row["ProjectId"] != DBNull.Value)
                    {
                        gridRow.Tag =
                            Convert.ToInt32(
                                row["ProjectId"]
                            );
                    }


                    // --------------------------------
                    // Project Title
                    // Your column name = colTitle
                    // SQL/DataTable column = Title
                    // --------------------------------

                    gridRow.Cells[
                        "colTitle"
                    ].Value =
                        row["Title"] != DBNull.Value
                            ? row["Title"].ToString()
                            : "";


                    // --------------------------------
                    // Proposed Amount
                    // --------------------------------

                    if (row["ProposedAmount"] != DBNull.Value)
                    {
                        decimal amount =
                            Convert.ToDecimal(
                                row["ProposedAmount"]
                            );

                        gridRow.Cells[
                            "colProposedAmount"
                        ].Value =
                            amount.ToString(
                                "₹ #,##0.00"
                            );
                    }
                    else
                    {
                        gridRow.Cells[
                            "colProposedAmount"
                        ].Value = "";
                    }


                    // --------------------------------
                    // Estimated Completion Date
                    // --------------------------------

                    if (row["EstimatedCompletionDate"]
                        != DBNull.Value)
                    {
                        DateTime estimatedCompletion =
                            Convert.ToDateTime(
                                row[
                                    "EstimatedCompletionDate"
                                ]
                            );

                        gridRow.Cells[
                            "colEstimatedCompletionDate"
                        ].Value =
                            estimatedCompletion.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells[
                            "colEstimatedCompletionDate"
                        ].Value = "";
                    }


                    // --------------------------------
                    // Submission Date
                    // --------------------------------

                    if (row["SubmissionDate"]
                        != DBNull.Value)
                    {
                        DateTime submissionDate =
                            Convert.ToDateTime(
                                row["SubmissionDate"]
                            );

                        gridRow.Cells[
                            "colSubmissionDate"
                        ].Value =
                            submissionDate.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells[
                            "colSubmissionDate"
                        ].Value = "";
                    }


                    // --------------------------------
                    // Proposal Status
                    // --------------------------------

                    if (row["Status"] != DBNull.Value &&
                        !string.IsNullOrWhiteSpace(
                            row["Status"].ToString()
                        ))
                    {
                        gridRow.Cells[
                            "colStatus"
                        ].Value =
                            row["Status"].ToString();
                    }
                    else
                    {
                        gridRow.Cells[
                            "colStatus"
                        ].Value = "Pending";
                    }
                }


                // ====================================
                // REMOVE AUTOMATIC ROW SELECTION
                // ====================================

                dgvProposals.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load proposals:\n" +
                    ex.Message,
                    "My Proposals Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ============================================
        // VIEW DETAILS BUTTON
        // ============================================

        private void btnViewDetails_Click(
            object? sender,
            EventArgs e)
        {
            // ========================================
            // CHECK IF A PROPOSAL IS SELECTED
            // ========================================

            if (dgvProposals.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a proposal first.",
                    "Select Proposal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            // ========================================
            // GET SELECTED ROW
            // ========================================

            DataGridViewRow selectedRow =
                dgvProposals.SelectedRows[0];


            // ========================================
            // GET PROPOSAL ID
            // ========================================

            object? proposalIdValue =
                selectedRow
                    .Cells["colProposalId"]
                    .Value;


            if (proposalIdValue == null ||
                proposalIdValue == DBNull.Value)
            {
                MessageBox.Show(
                    "Unable to identify the selected proposal.",
                    "Proposal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            int proposalId =
                Convert.ToInt32(
                    proposalIdValue
                );


            // ========================================
            // OPEN PROPOSAL DETAILS FORM
            // ========================================

            try
            {
                ProposalDetailsForm detailsForm =
                    new ProposalDetailsForm(
                        proposalId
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
        // BACK BUTTON
        // ============================================

        private void btnBack_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}