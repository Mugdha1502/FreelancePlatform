using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ProjectViewDetailsForm : Form
    {
        private readonly int projectId;
        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public ProjectViewDetailsForm(
            int projectId,
            int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.projectId = projectId;
            this.freelancerId = freelancerId;

            btnSubmitProposal.Click +=
                btnSubmitProposal_Click;

            btnBack.Click +=
                btnBack_Click;

            LoadProjectDetails();
        }


        // =====================================================
        // LOAD PROJECT DETAILS
        // =====================================================
        private void LoadProjectDetails()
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

                lblProjectTitleValue.Text =
                    project["Title"].ToString();

                lblDescriptionValue.Text =
                    project["Description"].ToString();

                lblBugdetValue.Text =
                    Convert.ToDecimal(
                        project["Budget"]
                    ).ToString("₹ #,##0.00");

                lblDeadlineValue.Text =
                    Convert.ToDateTime(
                        project["Deadline"]
                    ).ToString("dd MMM yyyy");

                lblDatePostedValue.Text =
                    Convert.ToDateTime(
                        project["DatePosted"]
                    ).ToString("dd MMM yyyy");

                lblStatusValue.Text =
                    project["Status"].ToString();


                // ---------------------------------------------
                // Check whether freelancer already applied
                // ---------------------------------------------
                bool alreadyApplied =
                    freelancerService
                    .ProposalAlreadyExists(
                        projectId,
                        freelancerId
                    );

                if (alreadyApplied)
                {
                    btnSubmitProposal.Text =
                        "Proposal Submitted";

                    btnSubmitProposal.Enabled =
                        false;
                }
                else
                {
                    string status =
                        project["Status"]
                        .ToString() ?? "";

                    if (!status.Equals(
                        "Open",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        btnSubmitProposal.Text =
                            "Project Closed";

                        btnSubmitProposal.Enabled =
                            false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load project details:\n" +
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
        private void btnSubmitProposal_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                bool alreadyApplied =
                    freelancerService
                    .ProposalAlreadyExists(
                        projectId,
                        freelancerId
                    );

                if (alreadyApplied)
                {
                    MessageBox.Show(
                        "You have already submitted a proposal for this project.",
                        "Proposal Already Submitted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                SubmitProposalForm proposalForm =
                    new SubmitProposalForm(
                        projectId,
                        freelancerId
                    );

                proposalForm.ShowDialog();

                // Refresh after returning
                LoadProjectDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open proposal form:\n" +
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