using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class PortfolioForm : Form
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

        public PortfolioForm(int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.freelancerId = freelancerId;

            // Connect button events
            btnAdd.Click += btnAdd_Click;
            btnView.Click += btnView_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnBack.Click += btnBack_Click;

            // DataGridView settings
            dgvPortfolio.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPortfolio.MultiSelect = false;
            dgvPortfolio.ReadOnly = true;
            dgvPortfolio.AllowUserToAddRows = false;
            dgvPortfolio.AllowUserToDeleteRows = false;

            // Load portfolio items
            LoadPortfolio();
        }


        // =====================================================
        // LOAD PORTFOLIO
        // =====================================================

        private void LoadPortfolio()
        {
            try
            {
                DataTable portfolio =
                    freelancerService.GetPortfolio(
                        freelancerId
                    );

                // Remove existing rows
                dgvPortfolio.Rows.Clear();


                // -------------------------------------------------
                // ADD DATABASE RECORDS TO GRID
                // -------------------------------------------------

                foreach (DataRow row in portfolio.Rows)
                {
                    int rowIndex =
                        dgvPortfolio.Rows.Add();

                    DataGridViewRow gridRow =
                        dgvPortfolio.Rows[rowIndex];


                    // Portfolio Item ID
                    // Hidden column
                    gridRow.Cells["colPortfolioItemId"].Value =
                        row["PortfolioItemId"];


                    // Project Title
                    gridRow.Cells["colTitle"].Value =
                        row["Title"]?.ToString() ?? "";


                    // Description
                    gridRow.Cells["colDescription"].Value =
                        row["Description"] == DBNull.Value
                            ? ""
                            : row["Description"]?.ToString() ?? "";


                    // Project URL
                    gridRow.Cells["colProjectUrl"].Value =
                        row["ProjectUrl"] == DBNull.Value
                            ? ""
                            : row["ProjectUrl"]?.ToString() ?? "";


                    // Completion Date
                    if (row["CompletionDate"] != DBNull.Value)
                    {
                        DateTime completionDate =
                            Convert.ToDateTime(
                                row["CompletionDate"]
                            );

                        gridRow.Cells["colCompletionDate"].Value =
                            completionDate.ToString(
                                "dd MMM yyyy"
                            );
                    }
                    else
                    {
                        gridRow.Cells["colCompletionDate"].Value =
                            "-";
                    }
                }


                // Do not automatically select first row
                dgvPortfolio.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load portfolio:\n" +
                    ex.Message,
                    "Portfolio Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // GET SELECTED PORTFOLIO ITEM ID
        // =====================================================

        private int? GetSelectedPortfolioItemId()
        {
            if (dgvPortfolio.SelectedRows.Count == 0)
            {
                return null;
            }


            object? value =
                dgvPortfolio.SelectedRows[0]
                    .Cells["colPortfolioItemId"]
                    .Value;


            if (value == null ||
                value == DBNull.Value)
            {
                return null;
            }


            if (int.TryParse(
                value.ToString(),
                out int portfolioItemId))
            {
                return portfolioItemId;
            }


            return null;
        }


        // =====================================================
        // ADD PORTFOLIO ITEM
        // =====================================================

        private void btnAdd_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                using PortfolioItemsForm form =
                    new PortfolioItemsForm(
                        freelancerId
                    );

                DialogResult result =
                    form.ShowDialog();


                // Reload only after successful save
                if (result == DialogResult.OK)
                {
                    LoadPortfolio();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open the portfolio item form:\n" +
                    ex.Message,
                    "Portfolio Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // VIEW PORTFOLIO ITEM
        // =====================================================

        private void btnView_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                int? portfolioItemId =
                    GetSelectedPortfolioItemId();


                // -------------------------------------------------
                // NOTHING SELECTED
                // -------------------------------------------------

                if (!portfolioItemId.HasValue)
                {
                    MessageBox.Show(
                        "Please select a portfolio item to view.",
                        "Select Item",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // -------------------------------------------------
                // OPEN ITEM IN VIEW MODE
                // -------------------------------------------------

                using PortfolioItemsForm form =
                    new PortfolioItemsForm(
                        freelancerId,
                        portfolioItemId.Value,
                        true
                    );

                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to view portfolio item:\n" +
                    ex.Message,
                    "Portfolio Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // EDIT PORTFOLIO ITEM
        // =====================================================

        private void btnEdit_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                int? portfolioItemId =
                    GetSelectedPortfolioItemId();


                // -------------------------------------------------
                // NOTHING SELECTED
                // -------------------------------------------------

                if (!portfolioItemId.HasValue)
                {
                    MessageBox.Show(
                        "Please select a portfolio item to edit.",
                        "Select Item",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // -------------------------------------------------
                // OPEN ITEM IN EDIT MODE
                // -------------------------------------------------

                using PortfolioItemsForm form =
                    new PortfolioItemsForm(
                        freelancerId,
                        portfolioItemId.Value
                    );

                DialogResult result =
                    form.ShowDialog();


                // Reload after successful update
                if (result == DialogResult.OK)
                {
                    LoadPortfolio();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to edit portfolio item:\n" +
                    ex.Message,
                    "Portfolio Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // DELETE PORTFOLIO ITEM
        // =====================================================

        private void btnDelete_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                int? portfolioItemId =
                    GetSelectedPortfolioItemId();


                // -------------------------------------------------
                // NOTHING SELECTED
                // -------------------------------------------------

                if (!portfolioItemId.HasValue)
                {
                    MessageBox.Show(
                        "Please select a portfolio item to delete.",
                        "Select Item",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // -------------------------------------------------
                // GET PROJECT TITLE
                // -------------------------------------------------

                string projectTitle =
                    dgvPortfolio.SelectedRows[0]
                        .Cells["colTitle"]
                        .Value?.ToString()
                    ?? "this item";


                // -------------------------------------------------
                // CONFIRM DELETE
                // -------------------------------------------------

                DialogResult confirmation =
                    MessageBox.Show(
                        "Are you sure you want to delete \"" +
                        projectTitle +
                        "\" from your portfolio?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );


                if (confirmation != DialogResult.Yes)
                {
                    return;
                }


                // -------------------------------------------------
                // DELETE FROM DATABASE
                // -------------------------------------------------

                bool deleted =
                    freelancerService.DeletePortfolioItem(
                        portfolioItemId.Value,
                        freelancerId
                    );


                // -------------------------------------------------
                // CHECK RESULT
                // -------------------------------------------------

                if (!deleted)
                {
                    MessageBox.Show(
                        "The portfolio item could not be deleted.",
                        "Delete Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // -------------------------------------------------
                // SUCCESS
                // -------------------------------------------------

                MessageBox.Show(
                    "Portfolio item deleted successfully.",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );


                // Refresh grid
                LoadPortfolio();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete portfolio item:\n" +
                    ex.Message,
                    "Delete Error",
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


        // =====================================================
        // DATAGRIDVIEW CELL CLICK
        // =====================================================
        // Designer already connects this event.
        // No code is required here at the moment.
        // =====================================================

        private void dgvPortfolio_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}