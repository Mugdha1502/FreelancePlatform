using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class FreelancerReviewsForms : Form
    {
        // =====================================================
        // FIELDS
        // =====================================================

        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public FreelancerReviewsForms(int freelancerId)
        {

            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.freelancerId = freelancerId;

            // We already created the columns manually
            dgvReviews.AutoGenerateColumns = false;

            // Connect Back button
            btnBack.Click += btnBack_Click;

            // Load freelancer reviews
            LoadReviews();
        }


        // =====================================================
        // LOAD REVIEWS
        // =====================================================

        private void LoadReviews()
        {
            try
            {
                // Get reviews belonging to this freelancer
                DataTable reviews =
                    freelancerService.GetReviews(
                        freelancerId
                    );


                // Remove existing rows before reloading
                dgvReviews.Rows.Clear();


                // =================================================
                // ADD REVIEWS TO DATAGRIDVIEW
                // =================================================

                foreach (DataRow row in reviews.Rows)
                {
                    int rowIndex =
                        dgvReviews.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvReviews.Rows[rowIndex];


                    // -------------------------------------------------
                    // PROJECT
                    // -------------------------------------------------

                    gridRow.Cells["colProject"].Value =
                        row["Project"] == DBNull.Value
                            ? "-"
                            : row["Project"]?.ToString() ?? "-";


                    // -------------------------------------------------
                    // CLIENT
                    // -------------------------------------------------

                    gridRow.Cells["colClient"].Value =
                        row["Client"] == DBNull.Value
                            ? "-"
                            : row["Client"]?.ToString() ?? "-";


                    // -------------------------------------------------
                    // RATING
                    // -------------------------------------------------

                    if (row["Rating"] != DBNull.Value)
                    {
                        gridRow.Cells["colRating"].Value =
                            row["Rating"].ToString() + " / 5";
                    }
                    else
                    {
                        gridRow.Cells["colRating"].Value =
                            "-";
                    }


                    // -------------------------------------------------
                    // COMMENT
                    // -------------------------------------------------

                    gridRow.Cells["colComment"].Value =
                        row["Comment"] == DBNull.Value
                            ? "No comment"
                            : row["Comment"]?.ToString()
                              ?? "No comment";


                    // -------------------------------------------------
                    // REVIEW DATE
                    // -------------------------------------------------

                    if (row["ReviewDate"] != DBNull.Value)
                    {
                        DateTime reviewDate =
                            Convert.ToDateTime(
                                row["ReviewDate"]
                            );

                        gridRow.Cells["colReviewDate"].Value =
                            reviewDate.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells["colReviewDate"].Value =
                            "-";
                    }
                }


                // Do not automatically select first review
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