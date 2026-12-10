using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientViewReviewForm : Form
    {
        private readonly int assignmentId;
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();

        public ClientViewReviewForm(
            int assignmentId,
            int clientId)
        {
            InitializeComponent();

            FormStyleHelper.ApplyStyle(this);

            this.assignmentId = assignmentId;
            this.clientId = clientId;

            btnBack.Click += btnBack_Click;

            LoadReviewDetails();
        }

        // =====================================================
        // LOAD REVIEW DETAILS
        // =====================================================
        private void LoadReviewDetails()
        {
            try
            {
                DataRow? review =
                    clientService.GetClientReviewDetails(
                        assignmentId,
                        clientId
                    );

                if (review == null)
                {
                    MessageBox.Show(
                        "Review details could not be found.",
                        "Review Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }

                txtProject.Text =
                    review["Project"] == DBNull.Value
                        ? "-"
                        : review["Project"].ToString();

                txtFreelancer.Text =
                    review["Freelancer"] == DBNull.Value
                        ? "-"
                        : review["Freelancer"].ToString();

                if (review["Rating"] != DBNull.Value)
                {
                    txtRating.Text =
                        review["Rating"].ToString() +
                        " / 5";
                }
                else
                {
                    txtRating.Text = "-";
                }

                txtComment.Text =
                    review["Comment"] == DBNull.Value
                        ? "-"
                        : review["Comment"].ToString();

                if (review["ReviewDate"] != DBNull.Value)
                {
                    txtReviewDate.Text =
                        Convert.ToDateTime(
                            review["ReviewDate"])
                        .ToString("dd MMM yyyy");
                }
                else
                {
                    txtReviewDate.Text = "-";
                }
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