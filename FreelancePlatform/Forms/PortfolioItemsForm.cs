using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class PortfolioItemsForm : Form
    {
        // =====================================================
        // FIELDS
        // =====================================================

        private readonly int freelancerId;
        private readonly int? portfolioItemId;
        private readonly bool viewOnly;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR - ADD MODE
        // =====================================================

        public PortfolioItemsForm(int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.freelancerId = freelancerId;
            this.portfolioItemId = null;
            this.viewOnly = false;


            // Form heading
            lblTitle.Text =
                "Add Portfolio Item";


            // Save button
            btnSave.Text =
                "Save";


            // Default date
            customDateTimePicker1.Value =
                DateTime.Today;


            // Connect events
            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;
        }


        // =====================================================
        // CONSTRUCTOR - EDIT MODE
        // =====================================================

        public PortfolioItemsForm(
            int freelancerId,
            int portfolioItemId)
        {
            InitializeComponent();

            this.freelancerId = freelancerId;
            this.portfolioItemId = portfolioItemId;
            this.viewOnly = false;


            // Form heading
            lblTitle.Text =
                "Edit Portfolio Item";


            // Update button
            btnSave.Text =
                "Update";


            // Connect events
            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;


            // Load existing information
            LoadPortfolioItem();
        }


        // =====================================================
        // CONSTRUCTOR - VIEW MODE
        // =====================================================

        public PortfolioItemsForm(
            int freelancerId,
            int portfolioItemId,
            bool viewOnly)
        {
            InitializeComponent();

            this.freelancerId = freelancerId;
            this.portfolioItemId = portfolioItemId;
            this.viewOnly = viewOnly;


            // Form heading
            lblTitle.Text =
                "View Portfolio Item";


            // -------------------------------------------------
            // VIEW MODE SETTINGS
            // -------------------------------------------------

            if (this.viewOnly)
            {
                // Hide Save button
                btnSave.Visible = false;


                // Make text fields read-only
                txtTitle.ReadOnly = true;
                txtDescription.ReadOnly = true;
                txtProjectUrl.ReadOnly = true;


                // Disable date editing
                customDateTimePicker1.Enabled = false;
            }


            // Only Back button is needed in View mode
            btnBack.Click += btnBack_Click;


            // Load existing information
            LoadPortfolioItem();
        }


        // =====================================================
        // LOAD PORTFOLIO ITEM
        // =====================================================

        private void LoadPortfolioItem()
        {
            try
            {
                if (!portfolioItemId.HasValue)
                {
                    return;
                }


                DataRow? item =
                    freelancerService.GetPortfolioItemById(
                        portfolioItemId.Value,
                        freelancerId
                    );


                // -------------------------------------------------
                // ITEM NOT FOUND
                // -------------------------------------------------

                if (item == null)
                {
                    MessageBox.Show(
                        "Portfolio item could not be found.",
                        "Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();

                    return;
                }


                // -------------------------------------------------
                // TITLE
                // -------------------------------------------------

                txtTitle.Text =
                    item["Title"]?.ToString()
                    ?? "";


                // -------------------------------------------------
                // DESCRIPTION
                // -------------------------------------------------

                txtDescription.Text =
                    item["Description"] == DBNull.Value
                        ? ""
                        : item["Description"]?.ToString()
                          ?? "";


                // -------------------------------------------------
                // PROJECT URL
                // -------------------------------------------------

                txtProjectUrl.Text =
                    item["ProjectUrl"] == DBNull.Value
                        ? ""
                        : item["ProjectUrl"]?.ToString()
                          ?? "";


                // -------------------------------------------------
                // COMPLETION DATE
                // -------------------------------------------------

                if (item["CompletionDate"] != DBNull.Value)
                {
                    customDateTimePicker1.Value =
                        Convert.ToDateTime(
                            item["CompletionDate"]
                        );
                }
                else
                {
                    customDateTimePicker1.Value =
                        DateTime.Today;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load portfolio item:\n" +
                    ex.Message,
                    "Portfolio Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // SAVE / UPDATE
        // =====================================================

        private void btnSave_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                // -------------------------------------------------
                // PREVENT SAVING IN VIEW MODE
                // -------------------------------------------------

                if (viewOnly)
                {
                    return;
                }


                // -------------------------------------------------
                // GET FORM VALUES
                // -------------------------------------------------

                string title =
                    txtTitle.Text.Trim();

                string description =
                    txtDescription.Text.Trim();

                string projectUrl =
                    txtProjectUrl.Text.Trim();

                DateTime completionDate =
                    customDateTimePicker1.Value;


                // =================================================
                // VALIDATION
                // =================================================


                // -------------------------------------------------
                // TITLE REQUIRED
                // -------------------------------------------------

                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show(
                        "Please enter the project title.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtTitle.Focus();

                    return;
                }


                // -------------------------------------------------
                // TITLE MAXIMUM LENGTH
                // Database: varchar(150)
                // -------------------------------------------------

                if (title.Length > 150)
                {
                    MessageBox.Show(
                        "Project title cannot exceed 150 characters.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtTitle.Focus();

                    return;
                }


                // -------------------------------------------------
                // DESCRIPTION MAXIMUM LENGTH
                // Database: varchar(500)
                // -------------------------------------------------

                if (description.Length > 500)
                {
                    MessageBox.Show(
                        "Description cannot exceed 500 characters.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtDescription.Focus();

                    return;
                }


                // -------------------------------------------------
                // PROJECT URL MAXIMUM LENGTH
                // Database: varchar(500)
                // -------------------------------------------------

                if (projectUrl.Length > 500)
                {
                    MessageBox.Show(
                        "Project URL cannot exceed 500 characters.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtProjectUrl.Focus();

                    return;
                }


                // -------------------------------------------------
                // PROJECT URL VALIDATION
                // URL is optional.
                // -------------------------------------------------

                if (!string.IsNullOrWhiteSpace(projectUrl))
                {
                    bool validUrl =
                        Uri.TryCreate(
                            projectUrl,
                            UriKind.Absolute,
                            out Uri? uriResult
                        )
                        &&
                        (
                            uriResult.Scheme ==
                            Uri.UriSchemeHttp

                            ||

                            uriResult.Scheme ==
                            Uri.UriSchemeHttps
                        );


                    if (!validUrl)
                    {
                        MessageBox.Show(
                            "Please enter a valid project URL.\n\n" +
                            "Example:\n" +
                            "https://github.com/username/project",
                            "Validation",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        txtProjectUrl.Focus();

                        return;
                    }
                }


                // -------------------------------------------------
                // COMPLETION DATE
                // -------------------------------------------------

                if (completionDate.Date >
                    DateTime.Today)
                {
                    MessageBox.Show(
                        "Completion date cannot be in the future.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // =================================================
                // ADD MODE
                // =================================================

                if (!portfolioItemId.HasValue)
                {
                    bool added =
                        freelancerService.AddPortfolioItem(
                            freelancerId,
                            title,
                            description,
                            projectUrl,
                            completionDate
                        );


                    if (!added)
                    {
                        MessageBox.Show(
                            "The portfolio item could not be added.",
                            "Portfolio",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }


                    MessageBox.Show(
                        "Portfolio item added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }


                // =================================================
                // EDIT MODE
                // =================================================

                else
                {
                    bool updated =
                        freelancerService.UpdatePortfolioItem(
                            portfolioItemId.Value,
                            freelancerId,
                            title,
                            description,
                            projectUrl,
                            completionDate
                        );


                    if (!updated)
                    {
                        MessageBox.Show(
                            "The portfolio item could not be updated.",
                            "Portfolio",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }


                    MessageBox.Show(
                        "Portfolio item updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }


                // =================================================
                // RETURN SUCCESS TO PORTFOLIO FORM
                // =================================================

                DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save portfolio item:\n" +
                    ex.Message,
                    "Portfolio Error",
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
            DialogResult =
                DialogResult.Cancel;

            Close();
        }
    }
}