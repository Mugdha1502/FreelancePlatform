using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientAddReviewForm : Form
    {
        private readonly int assignmentId;
        private readonly int freelancerId;
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();

        public ClientAddReviewForm(
            int assignmentId,
            int freelancerId,
            int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.assignmentId = assignmentId;
            this.freelancerId = freelancerId;
            this.clientId = clientId;

            SetupRating();

            btnSubmitReview.Click +=
                btnSubmitReview_Click;

            txtBack.Click +=
                txtBack_Click;

            LoadReviewProjectDetails();
        }

        // =====================================================
        // SETUP RATING
        // =====================================================
        private void SetupRating()
        {
            cmbRating.Items.Clear();

            cmbRating.Items.Add("1");
            cmbRating.Items.Add("2");
            cmbRating.Items.Add("3");
            cmbRating.Items.Add("4");
            cmbRating.Items.Add("5");

            cmbRating.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRating.SelectedIndex = -1;
        }

        // =====================================================
        // LOAD PROJECT AND FREELANCER
        // =====================================================
        private void LoadReviewProjectDetails()
        {
            try
            {
                DataRow? details =
                    clientService
                        .GetClientReviewProjectDetails(
                            assignmentId,
                            clientId
                        );

                if (details == null)
                {
                    MessageBox.Show(
                        "The completed project could not be found.",
                        "Project Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }

                txtProject.Text =
                    details["Project"] == DBNull.Value
                        ? "-"
                        : details["Project"].ToString();

                txtFreelancer.Text =
                    details["Freelancer"] == DBNull.Value
                        ? "-"
                        : details["Freelancer"].ToString();

                txtProject.ReadOnly = true;
                txtFreelancer.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load review details:\n" +
                    ex.Message,
                    "Review Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // SUBMIT REVIEW
        // =====================================================
        private void btnSubmitReview_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (cmbRating.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Please select a rating from 1 to 5.",
                        "Rating Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                string comment =
                    txtComment.Text.Trim();

                if (string.IsNullOrWhiteSpace(comment))
                {
                    MessageBox.Show(
                        "Please enter a review comment.",
                        "Comment Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtComment.Focus();
                    return;
                }

                int rating =
                    Convert.ToInt32(
                        cmbRating.SelectedItem.ToString());

                bool alreadyExists =
                    clientService.ClientReviewExists(
                        assignmentId,
                        clientId
                    );

                if (alreadyExists)
                {
                    MessageBox.Show(
                        "A review has already been submitted for this project.",
                        "Review Already Added",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                    return;
                }

                bool success =
                    clientService.AddClientReview(
                        assignmentId,
                        clientId,
                        freelancerId,
                        rating,
                        comment
                    );

                if (success)
                {
                    MessageBox.Show(
                        "Review submitted successfully.",
                        "Review Added",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "The review could not be submitted.",
                        "Review Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit review:\n" +
                    ex.Message,
                    "Review Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // BACK
        // =====================================================
        private void txtBack_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}