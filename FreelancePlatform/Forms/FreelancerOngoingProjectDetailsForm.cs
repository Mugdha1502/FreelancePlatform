using System;
using System.Data;
using System.Windows.Forms;
using FreelancePlatform.Helpers;
using FreelancePlatform.Services;

namespace FreelancePlatform.Forms
{
    public partial class FreelancerOngoingProjectDetailsForm : Form
    {
        // =====================================================
        // PROJECT INFORMATION
        // =====================================================
        private readonly int projectId;
        private readonly int freelancerId;

        private int assignmentId;


        // =====================================================
        // SERVICE
        // =====================================================
        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public FreelancerOngoingProjectDetailsForm(
            int projectId,
            int freelancerId)
        {
            InitializeComponent();

            this.projectId = projectId;
            this.freelancerId = freelancerId;

            FormStyleHelper.ApplyStyle(this);

            ConfigureForm();

            // Connect buttons
            btnUpdateProgress.Click +=
                btnUpdateProgress_Click;

            btnMarkCompleted.Click +=
                btnMarkCompleted_Click;

            btnBack.Click +=
                btnBack_Click;

            LoadProjectDetails();
        }


        // =====================================================
        // CONFIGURE FORM
        // =====================================================
        private void ConfigureForm()
        {
            // Project information is view-only
            txtProjectTitle.ReadOnly = true;
            txtClient.ReadOnly = true;
            txtDescription.ReadOnly = true;
            txtAgreedAmount.ReadOnly = true;
            txtStartDate.ReadOnly = true;
            txtDeadline.ReadOnly = true;
            txtStatus.ReadOnly = true;

            // Progress can only be selected
            cmbProgress.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbProgress.Items.Clear();

            cmbProgress.Items.Add("0%");
            cmbProgress.Items.Add("25%");
            cmbProgress.Items.Add("50%");
            cmbProgress.Items.Add("75%");
            cmbProgress.Items.Add("100%");
        }


        // =====================================================
        // LOAD ONGOING PROJECT DETAILS
        // =====================================================
        private void LoadProjectDetails()
        {
            try
            {
                DataRow? project =
                    freelancerService
                    .GetOngoingProjectDetails(
                        projectId,
                        freelancerId
                    );

                if (project == null)
                {
                    MessageBox.Show(
                        "Ongoing project could not be found.",
                        "Project Details",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }


                // Store AssignmentId for progress/completion
                assignmentId =
                    Convert.ToInt32(
                        project["AssignmentId"]
                    );


                // Project title
                txtProjectTitle.Text =
                    project["ProjectTitle"]
                    .ToString();


                // Client
                txtClient.Text =
                    project["ClientName"]
                    .ToString();


                // Description
                txtDescription.Text =
                    project["Description"]
                    .ToString();


                // Agreed amount
                txtAgreedAmount.Text =
                    Convert.ToDecimal(
                        project["AgreedAmount"]
                    )
                    .ToString("₹ #,##0.00");


                // Start date
                txtStartDate.Text =
                    Convert.ToDateTime(
                        project["StartDate"]
                    )
                    .ToString("dd MMM yyyy");


                // Deadline
                txtDeadline.Text =
                    Convert.ToDateTime(
                        project["AgreedDeadline"]
                    )
                    .ToString("dd MMM yyyy");


                // Status
                txtStatus.Text =
                    project["Status"]
                    .ToString();


                // Current progress
                int progress =
                    Convert.ToInt32(
                        project["ProgressPercentage"]
                    );

                string progressText =
                    progress + "%";


                // In case database contains a value
                // other than 0, 25, 50, 75 or 100
                if (!cmbProgress.Items.Contains(
                    progressText))
                {
                    cmbProgress.Items.Add(
                        progressText
                    );
                }

                cmbProgress.SelectedItem =
                    progressText;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load project details:\n" +
                    ex.Message,
                    "Project Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // UPDATE PROJECT PROGRESS
        // =====================================================
        private void btnUpdateProgress_Click(
            object? sender,
            EventArgs e)
        {
            if (cmbProgress.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select project progress.",
                    "Update Progress",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }


            try
            {
                string progressText =
                    cmbProgress
                    .SelectedItem
                    .ToString()!
                    .Replace("%", "");


                int progress =
                    Convert.ToInt32(
                        progressText
                    );


                bool updated =
                    freelancerService
                    .UpdateProjectProgress(
                        assignmentId,
                        freelancerId,
                        progress
                    );


                if (updated)
                {
                    MessageBox.Show(
                        "Project progress updated successfully.",
                        "Update Progress",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Reload latest data
                    LoadProjectDetails();
                }
                else
                {
                    MessageBox.Show(
                        "Project progress could not be updated.",
                        "Update Progress",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update project progress:\n" +
                    ex.Message,
                    "Update Progress",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // MARK PROJECT AS COMPLETED
        // =====================================================
        private void btnMarkCompleted_Click(
            object? sender,
            EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to mark this project as completed?",
                    "Complete Project",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );


            if (result != DialogResult.Yes)
            {
                return;
            }


            try
            {
                bool completed =
                    freelancerService
                    .MarkProjectAsCompleted(
                        assignmentId,
                        projectId,
                        freelancerId
                    );


                if (completed)
                {
                    MessageBox.Show(
                        "Project marked as completed successfully.",
                        "Project Completed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );


                    // This allows the previous form
                    // to know that something changed.
                    DialogResult =
                        DialogResult.OK;

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Project could not be marked as completed.",
                        "Project Completed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to complete project:\n" +
                    ex.Message,
                    "Project Completed",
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
            Close();
        }
    }
}