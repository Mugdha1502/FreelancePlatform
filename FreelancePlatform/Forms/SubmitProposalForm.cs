using System;
using System.Data;
using System.Windows.Forms;
using FreelancePlatform.Services;
using FreelancePlatform.Helpers;

namespace FreelancePlatform.Forms
{
    public partial class SubmitProposalForm : Form
    {
        private readonly int projectId;
        private readonly int freelancerId;

        private decimal projectBudget;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public SubmitProposalForm(
            int projectId,
            int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.projectId = projectId;
            this.freelancerId = freelancerId;

            btnsubmit.Click +=
                btnsubmit_Click;

            btnBack.Click +=
                btnBack_Click;

            // Freelancer cannot select a past date
            customDateTimePicker1.MinDate =
                DateTime.Today.AddDays(1);

            LoadProjectInformation();
        }


        // =====================================================
        // LOAD PROJECT INFORMATION
        // =====================================================
        private void LoadProjectInformation()
        {
            try
            {
                DataRow? project =
                    freelancerService
                    .GetProjectById(
                        projectId
                    );

                if (project == null)
                {
                    MessageBox.Show(
                        "Project could not be found.",
                        "Project Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    this.Close();
                    return;
                }

                lblProjectValue.Text =
                    project["Title"].ToString();

                projectBudget =
                    Convert.ToDecimal(
                        project["Budget"]
                    );

                lblBudgetValue.Text =
                    projectBudget.ToString(
                        "₹ #,##0.00"
                    );


                // ---------------------------------------------
                // Make sure project is still open
                // ---------------------------------------------
                string status =
                    project["Status"]
                    .ToString() ?? "";

                if (!status.Equals(
                    "Open",
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "This project is no longer accepting proposals.",
                        "Project Closed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    btnsubmit.Enabled = false;
                    return;
                }


                // ---------------------------------------------
                // Prevent duplicate proposal
                // ---------------------------------------------
                bool alreadySubmitted =
                    freelancerService
                    .ProposalAlreadyExists(
                        projectId,
                        freelancerId
                    );

                if (alreadySubmitted)
                {
                    MessageBox.Show(
                        "You have already submitted a proposal for this project.",
                        "Proposal Already Submitted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    btnsubmit.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load project information:\n" +
                    ex.Message,
                    "Project Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // SUBMIT PROPOSAL
        // =====================================================
        private void btnsubmit_Click(
            object? sender,
            EventArgs e)
        {
            // ---------------------------------------------
            // Proposed amount validation
            // ---------------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtProposedAmount.Text))
            {
                MessageBox.Show(
                    "Please enter your proposed amount.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtProposedAmount.Focus();
                return;
            }


            decimal proposedAmount;

            if (!decimal.TryParse(
                txtProposedAmount.Text.Trim(),
                out proposedAmount))
            {
                MessageBox.Show(
                    "Please enter a valid proposed amount.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtProposedAmount.Focus();
                return;
            }


            if (proposedAmount <= 0)
            {
                MessageBox.Show(
                    "Proposed amount must be greater than zero.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtProposedAmount.Focus();
                return;
            }


            // ---------------------------------------------
            // Proposal message validation
            // ---------------------------------------------
            string proposalMessage =
                rtbProposalMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(
                proposalMessage))
            {
                MessageBox.Show(
                    "Please enter your proposal message.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                rtbProposalMessage.Focus();
                return;
            }


            // ---------------------------------------------
            // Estimated completion validation
            // ---------------------------------------------
            DateTime estimatedCompletion =
                customDateTimePicker1.Value.Date;

            if (estimatedCompletion <= DateTime.Today)
            {
                MessageBox.Show(
                    "Estimated completion date must be a future date.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            try
            {
                // -----------------------------------------
                // Check duplicate again before INSERT
                // -----------------------------------------
                bool alreadySubmitted =
                    freelancerService
                    .ProposalAlreadyExists(
                        projectId,
                        freelancerId
                    );

                if (alreadySubmitted)
                {
                    MessageBox.Show(
                        "You have already submitted a proposal for this project.",
                        "Proposal Already Submitted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    btnsubmit.Enabled = false;
                    return;
                }


                // -----------------------------------------
                // Confirm submission
                // -----------------------------------------
                DialogResult result =
                    MessageBox.Show(
                        "Are you sure you want to submit this proposal?",
                        "Confirm Proposal",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                if (result != DialogResult.Yes)
                {
                    return;
                }


                // -----------------------------------------
                // INSERT PROPOSAL
                // -----------------------------------------
                bool success =
                    freelancerService
                    .SubmitProposal(
                        projectId,
                        freelancerId,
                        proposedAmount,
                        proposalMessage,
                        estimatedCompletion
                    );


                if (success)
                {
                    MessageBox.Show(
                        "Proposal submitted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Proposal could not be submitted.",
                        "Proposal Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit proposal:\n" +
                    ex.Message,
                    "Proposal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // BACK
        // =====================================================
        private void btnBack_Click(
            object? sender,
            EventArgs e)
        {
            this.Close();
        }
    }
}