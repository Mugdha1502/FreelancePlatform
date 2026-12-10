using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientReviewsForm : Form
    {
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();

        public ClientReviewsForm(int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.clientId = clientId;

            dgvReviews.AutoGenerateColumns = false;

            btnAddReview.Click += btnAddReview_Click;
            btnViewReview.Click += btnViewReview_Click;
            btnBack.Click += btnBack_Click;

            LoadReviews();
        }

        // =====================================================
        // LOAD COMPLETED PROJECTS / REVIEWS
        // =====================================================
        private void LoadReviews()
        {
            try
            {
                DataTable reviews =
                    clientService
                        .GetClientReviewProjects(clientId);

                dgvReviews.Rows.Clear();

                foreach (DataRow row in reviews.Rows)
                {
                    int rowIndex =
                        dgvReviews.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvReviews.Rows[rowIndex];

                    gridRow.Cells["colAssignmentId"].Value =
                        row["AssignmentId"];

                    gridRow.Cells["colFreelancerId"].Value =
                        row["FreelancerId"];

                    gridRow.Cells["colProject"].Value =
                        row["Project"] == DBNull.Value
                            ? "-"
                            : row["Project"].ToString();

                    gridRow.Cells["colFreelancer"].Value =
                        row["Freelancer"] == DBNull.Value
                            ? "-"
                            : row["Freelancer"].ToString();

                    if (row["CompletionDate"] != DBNull.Value)
                    {
                        gridRow.Cells["colCompletionDate"].Value =
                            Convert.ToDateTime(
                                row["CompletionDate"])
                            .ToString("dd MMM yyyy");
                    }
                    else
                    {
                        gridRow.Cells["colCompletionDate"].Value =
                            "-";
                    }

                    if (row["Rating"] != DBNull.Value)
                    {
                        gridRow.Cells["colRating"].Value =
                            row["Rating"].ToString() + " / 5";

                        gridRow.Cells["colReviewStatus"].Value =
                            "Reviewed";
                    }
                    else
                    {
                        gridRow.Cells["colRating"].Value = "-";

                        gridRow.Cells["colReviewStatus"].Value =
                            "Not Reviewed";
                    }
                }

                dgvReviews.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load reviews:\n" +
                    ex.Message,
                    "Reviews Error",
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
            if (dgvReviews.SelectedRows.Count == 0)
            {
                return null;
            }

            object? value =
                dgvReviews.SelectedRows[0]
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
        // GET SELECTED FREELANCER ID
        // =====================================================
        private int? GetSelectedFreelancerId()
        {
            if (dgvReviews.SelectedRows.Count == 0)
            {
                return null;
            }

            object? value =
                dgvReviews.SelectedRows[0]
                    .Cells["colFreelancerId"]
                    .Value;

            if (value == null ||
                value == DBNull.Value)
            {
                return null;
            }

            if (int.TryParse(
                value.ToString(),
                out int freelancerId))
            {
                return freelancerId;
            }

            return null;
        }

        // =====================================================
        // ADD REVIEW
        // =====================================================
        private void btnAddReview_Click(
            object? sender,
            EventArgs e)
        {
            int? assignmentId =
                GetSelectedAssignmentId();

            int? freelancerId =
                GetSelectedFreelancerId();

            if (!assignmentId.HasValue ||
                !freelancerId.HasValue)
            {
                MessageBox.Show(
                    "Please select a completed project.",
                    "Select Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            bool alreadyReviewed =
                clientService.ClientReviewExists(
                    assignmentId.Value,
                    clientId
                );

            if (alreadyReviewed)
            {
                MessageBox.Show(
                    "You have already reviewed this project.",
                    "Review Already Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            using ClientAddReviewForm form =
                new ClientAddReviewForm(
                    assignmentId.Value,
                    freelancerId.Value,
                    clientId
                );

            form.ShowDialog();

            LoadReviews();
        }

        // =====================================================
        // VIEW REVIEW
        // =====================================================
        private void btnViewReview_Click(
            object? sender,
            EventArgs e)
        {
            int? assignmentId =
                GetSelectedAssignmentId();

            if (!assignmentId.HasValue)
            {
                MessageBox.Show(
                    "Please select a project.",
                    "Select Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            bool reviewExists =
                clientService.ClientReviewExists(
                    assignmentId.Value,
                    clientId
                );

            if (!reviewExists)
            {
                MessageBox.Show(
                    "No review has been submitted for this project yet.",
                    "No Review",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            using ClientViewReviewForm form =
                new ClientViewReviewForm(
                    assignmentId.Value,
                    clientId
                );

            form.ShowDialog();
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