using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientDashboard : Form
    {
        // =========================================================
        // FIELDS
        // =========================================================

        // Logged-in user's UserId
        private readonly int userId;

        // Logged-in user's full name
        private readonly string fullName;

        // ClientId from Clients table
        private int clientId;

        // Client service
        private readonly ClientService clientService =
            new ClientService();


        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public ClientDashboard(int userId, string fullName)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            btnLogout.Click += btnLogout_Click;
            this.userId = userId;
            this.fullName = fullName;

            // Display logged-in user's name
            lblWelcome.Text = "Welcome, " + fullName;

            // Style Recent Projects table
            StyleRecentProjectsGrid();

            // Load dashboard information
            LoadDashboard();
        }


        // =========================================================
        // LOAD DASHBOARD DATA
        // =========================================================
        private void LoadDashboard()
        {
            try
            {
                // -------------------------------------------------
                // Find ClientId belonging to logged-in UserId
                // -------------------------------------------------
                clientId =
                    clientService.GetClientId(userId);

                if (clientId == 0)
                {
                    MessageBox.Show(
                        "Client profile could not be found.",
                        "Profile Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }


                // -------------------------------------------------
                // Dashboard Statistics
                // -------------------------------------------------
                int totalProjects =
                    clientService.GetTotalProjects(clientId);

                int ongoingProjects =
                    clientService.GetOngoingProjects(clientId);

                int completedProjects =
                    clientService.GetCompletedProjects(clientId);


                // -------------------------------------------------
                // Display Project Counts
                // -------------------------------------------------
                lblTotalProjectsCount.Text =
                    totalProjects.ToString();

                lblOngoingCount.Text =
                    ongoingProjects.ToString();

                lblCompletedCount.Text =
                    completedProjects.ToString();


                // -------------------------------------------------
                // Load Recent Projects
                // -------------------------------------------------
                dgvRecentProjects.DataSource =
                    clientService.GetRecentProjects(clientId);


                // -------------------------------------------------
                // Format Budget
                // Example:
                // 25000.00 -> ₹ 25,000.00
                // -------------------------------------------------
                DataGridViewColumn? budgetColumn =
                    dgvRecentProjects.Columns["Budget"];

                if (budgetColumn != null)
                {
                    budgetColumn.DefaultCellStyle.Format =
                        "₹ #,##0.00";

                    budgetColumn.FillWeight = 90;
                }


                // -------------------------------------------------
                // Format Deadline
                // Example:
                // 15-10-2026 -> 15 Oct 2026
                // -------------------------------------------------
                DataGridViewColumn? deadlineColumn =
                    dgvRecentProjects.Columns["Deadline"];

                if (deadlineColumn != null)
                {
                    deadlineColumn.DefaultCellStyle.Format =
                        "dd MMM yyyy";

                    deadlineColumn.FillWeight = 100;
                }


                // -------------------------------------------------
                // Set Title Column Width
                // -------------------------------------------------
                DataGridViewColumn? titleColumn =
                    dgvRecentProjects.Columns["Title"];

                if (titleColumn != null)
                {
                    titleColumn.FillWeight = 180;
                }


                // -------------------------------------------------
                // Set Status Column Width
                // -------------------------------------------------
                DataGridViewColumn? statusColumn =
                    dgvRecentProjects.Columns["Status"];

                if (statusColumn != null)
                {
                    statusColumn.FillWeight = 80;
                }


                // Remove automatic row selection
                dgvRecentProjects.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard:\n" +
                    ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // STYLE RECENT PROJECTS DATAGRIDVIEW
        // =========================================================
        private void StyleRecentProjectsGrid()
        {
            // -------------------------------------------------
            // General Table Settings
            // -------------------------------------------------
            dgvRecentProjects.BackgroundColor =
                Color.Lavender;

            dgvRecentProjects.BorderStyle =
                BorderStyle.FixedSingle;

            dgvRecentProjects.EnableHeadersVisualStyles =
                false;

            dgvRecentProjects.RowHeadersVisible =
                false;

            dgvRecentProjects.AllowUserToAddRows =
                false;

            dgvRecentProjects.AllowUserToDeleteRows =
                false;

            dgvRecentProjects.AllowUserToResizeRows =
                false;

            dgvRecentProjects.ReadOnly =
                true;

            dgvRecentProjects.MultiSelect =
                false;

            dgvRecentProjects.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRecentProjects.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;


            // -------------------------------------------------
            // Column Header Design
            // -------------------------------------------------
            dgvRecentProjects
                .ColumnHeadersDefaultCellStyle
                .BackColor =
                Color.DarkSlateBlue;

            dgvRecentProjects
                .ColumnHeadersDefaultCellStyle
                .ForeColor =
                Color.White;

            dgvRecentProjects
                .ColumnHeadersDefaultCellStyle
                .Font =
                new Font(
                    "Times New Roman",
                    14,
                    FontStyle.Bold
                );

            dgvRecentProjects
                .ColumnHeadersDefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvRecentProjects.ColumnHeadersHeight =
                45;


            // -------------------------------------------------
            // Normal Row Design
            // -------------------------------------------------
            dgvRecentProjects
                .DefaultCellStyle
                .BackColor =
                Color.Lavender;

            dgvRecentProjects
                .DefaultCellStyle
                .ForeColor =
                Color.DarkBlue;

            dgvRecentProjects
                .DefaultCellStyle
                .Font =
                new Font(
                    "Times New Roman",
                    12,
                    FontStyle.Regular
                );

            dgvRecentProjects
                .DefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // -------------------------------------------------
            // Selected Row Design
            // -------------------------------------------------
            dgvRecentProjects
                .DefaultCellStyle
                .SelectionBackColor =
                Color.MediumPurple;

            dgvRecentProjects
                .DefaultCellStyle
                .SelectionForeColor =
                Color.White;


            // -------------------------------------------------
            // Row Height
            // -------------------------------------------------
            dgvRecentProjects.RowTemplate.Height =
                45;


            // -------------------------------------------------
            // Grid Lines
            // -------------------------------------------------
            dgvRecentProjects.GridColor =
                Color.MediumPurple;

            dgvRecentProjects.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
        }


        // =========================================================
        // QUICK POST NEW PROJECT BUTTON
        // =========================================================
        private void btnQuickPostProject_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using PostProjectForm postProjectForm =
                    new PostProjectForm(clientId);

                if (postProjectForm.ShowDialog() ==
                    DialogResult.OK)
                {
                    // Refresh dashboard after project is posted
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open Post Project:\n" +
                    ex.Message,
                    "Post Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // SIDEBAR POST PROJECT BUTTON
        // =========================================================
        private void btnPostProject_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using PostProjectForm postProjectForm =
                    new PostProjectForm(clientId);

                if (postProjectForm.ShowDialog() ==
                    DialogResult.OK)
                {
                    // Refresh dashboard after project is posted
                    LoadDashboard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open Post Project:\n" +
                    ex.Message,
                    "Post Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // DASHBOARD BUTTON
        // =========================================================
        private void btnDashboard_Click(
            object sender,
            EventArgs e)
        {
            // Already on Dashboard.
            // Refresh current dashboard information.
            LoadDashboard();
        }


        // =========================================================
        // MY PROJECTS BUTTON
        // =========================================================
        private void btnMyProjects_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using MyProjectsForm myProjectsForm =
                    new MyProjectsForm(clientId);

                myProjectsForm.ShowDialog();

                // Refresh after returning
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open My Projects:\n" +
                    ex.Message,
                    "My Projects",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // FREELANCERS BUTTON
        // =========================================================
        private void btnFreelancers_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using FreelancersForm freelancersForm =
                    new FreelancersForm(
                        userId,
                        fullName
                    );

                freelancersForm.ShowDialog();

                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open Freelancers:\n" +
                    ex.Message,
                    "Freelancers",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // PROPOSALS BUTTON
        // =========================================================
        private void btnProposals_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using ReceivedProposalsForm receivedProposalsForm =
                    new ReceivedProposalsForm(clientId);

                receivedProposalsForm.ShowDialog();

                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open Proposals:\n" +
                    ex.Message,
                    "Proposals",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // ONGOING PROJECTS BUTTON
        // =========================================================
        private void btnOngoing_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                using ClientOngoingProjectForm form =
                    new ClientOngoingProjectForm(clientId);

                form.ShowDialog();

                // Refresh counts after returning
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open ongoing projects:\n" +
                    ex.Message,
                    "Ongoing Projects",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // COMPLETED PROJECTS BUTTON
        // =========================================================
        private void btnCompleted_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using ClientCompletedProjectsForm form =
                    new ClientCompletedProjectsForm(clientId);

                form.ShowDialog();

                // Refresh dashboard counts after returning
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open completed projects:\n" +
                    ex.Message,
                    "Completed Projects",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // REVIEWS BUTTON
        // =========================================================
        private void btnReviews_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using ClientReviewsForm form =
                    new ClientReviewsForm(clientId);

                form.ShowDialog();

                // Refresh after returning
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open reviews:\n" +
                    ex.Message,
                    "Reviews",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // MY PROFILE BUTTON
        // =========================================================
        private void btnProfile_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using ClientMyProfileForm form =
                    new ClientMyProfileForm(clientId);

                form.ShowDialog();

                // Refresh after profile changes
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open your profile:\n" +
                    ex.Message,
                    "My Profile",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

       
            private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Login loginForm = new Login();

                loginForm.Show();

                this.Close();
            }
        }
    }
    }
