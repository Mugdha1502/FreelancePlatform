using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class FreelancerDashboard : Form
    {
        // =====================================================
        // LOGGED-IN USER INFORMATION
        // =====================================================
        private readonly int userId;
        private readonly string fullName;
        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public FreelancerDashboard(
            int userId,
            string fullName)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.userId = userId;
            this.fullName = fullName;

            // Display freelancer name
            lblWelcome.Text =
                "Welcome, " + fullName + "!";

            // Get FreelancerId using logged-in UserId
            freelancerId =
                freelancerService.GetFreelancerId(userId);

            // Check whether freelancer profile exists
            if (freelancerId == 0)
            {
                MessageBox.Show(
                    "Freelancer profile could not be found.",
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            // =================================================
            // CONNECT SIDEBAR BUTTONS
            // =================================================

            btnDashboard.Click +=
                btnDashboard_Click;

            btnAvailableProjects.Click +=
                btnAvailableProjects_Click;

            btnMyProposals.Click +=
                btnMyProposals_Click;

            btnCompletedProjects.Click +=
                btnCompletedProjects_Click;

            btnPortfolio.Click +=
                btnPortfolio_Click;

            btnProfile.Click +=
                btnProfile_Click;

            btnLogout.Click +=
                btnLogout_Click;


            // Load dashboard when form opens
            LoadDashboard();
        }


        // =====================================================
        // LOAD DASHBOARD
        // =====================================================
        private void LoadDashboard()
        {
            try
            {
                lblRecentProjects.Text =
                    "Recent / Available Projects";

                LoadDashboardCounts();

                LoadRecentProjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load freelancer dashboard:\n" +
                    ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // LOAD DASHBOARD COUNTS
        // =====================================================
        private void LoadDashboardCounts()
        {
            int availableProjects =
                freelancerService
                .GetAvailableProjectsCount();

            int pendingProposals =
                freelancerService
                .GetPendingProposalsCount(
                    freelancerId
                );

            int ongoingProjects =
                freelancerService
                .GetOngoingProjectsCount(
                    freelancerId
                );


            // Available Projects
            lblTotalProjectsCount.Text =
                availableProjects.ToString();

            // Pending Proposals
            lblOngoingCount.Text =
                pendingProposals.ToString();

            // Ongoing Projects
            lblCompletedCount.Text =
                ongoingProjects.ToString();
        }


        // =====================================================
        // LOAD RECENT AVAILABLE PROJECTS
        // =====================================================
        private void LoadRecentProjects()
        {
            DataTable projects =
                freelancerService
                .GetRecentAvailableProjects();

            dgvRecentProjects.DataSource =
                projects;

            FormatProjectGrid();

            dgvRecentProjects.ClearSelection();
        }


        // =====================================================
        // FORMAT RECENT PROJECT GRID
        // =====================================================
        private void FormatProjectGrid()
        {
            // Hide ProjectId
            if (dgvRecentProjects.Columns["ProjectId"] != null)
            {
                dgvRecentProjects
                    .Columns["ProjectId"]
                    .Visible = false;
            }


            // Project Title
            if (dgvRecentProjects.Columns["Title"] != null)
            {
                dgvRecentProjects
                    .Columns["Title"]
                    .HeaderText =
                    "Project Title";
            }


            // Budget
            if (dgvRecentProjects.Columns["Budget"] != null)
            {
                dgvRecentProjects
                    .Columns["Budget"]
                    .DefaultCellStyle
                    .Format =
                    "₹ #,##0.00";
            }


            // Deadline
            if (dgvRecentProjects.Columns["Deadline"] != null)
            {
                dgvRecentProjects
                    .Columns["Deadline"]
                    .DefaultCellStyle
                    .Format =
                    "dd MMM yyyy";
            }


            // Date Posted
            if (dgvRecentProjects.Columns["DatePosted"] != null)
            {
                dgvRecentProjects
                    .Columns["DatePosted"]
                    .HeaderText =
                    "Date Posted";

                dgvRecentProjects
                    .Columns["DatePosted"]
                    .DefaultCellStyle
                    .Format =
                    "dd MMM yyyy";
            }
        }


        // =====================================================
        // DASHBOARD BUTTON
        // =====================================================
        private void btnDashboard_Click(
            object? sender,
            EventArgs e)
        {
            LoadDashboard();
        }


        // =====================================================
        // AVAILABLE PROJECTS BUTTON
        // =====================================================
        private void btnAvailableProjects_Click(object? sender, EventArgs e)
        {
            AvailableProjectsForm form =
                new AvailableProjectsForm(freelancerId);

            form.ShowDialog();

            LoadDashboard();
        }


        // =====================================================
        // MY PROPOSALS BUTTON
        // =====================================================
        private void btnMyProposals_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                MyProposalForm myProposalForm =
                    new MyProposalForm(
                        freelancerId
                    );

                myProposalForm.ShowDialog();

                // Refresh dashboard after closing form
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open My Proposals:\n" +
                    ex.Message,
                    "Proposal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // ONGOING PROJECTS BUTTON
        // =====================================================
        private void OpenOngoingProjectsForm()
        {
            try
            {
                using OngoingProjectsForm form =
                    new OngoingProjectsForm(freelancerId);

                form.ShowDialog();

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


        // =====================================================
        // COMPLETED PROJECTS BUTTON
        // =====================================================
        private void btnCompletedProjects_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                using FreelancerCompletedProjectsForm form =
                    new FreelancerCompletedProjectsForm(freelancerId);

                form.ShowDialog();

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


        // =====================================================
        // PORTFOLIO BUTTON
        // =====================================================

        private void btnPortfolio_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (freelancerId <= 0)
                {
                    MessageBox.Show(
                        "Freelancer profile could not be found.",
                        "Portfolio",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                using PortfolioForm form =
                    new PortfolioForm(freelancerId);

                form.ShowDialog();

                // Refresh dashboard after returning
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open portfolio:\n" +
                    ex.Message,
                    "Portfolio Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // PROFILE BUTTON
        // =====================================================
        private void btnProfile_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                DataRow? freelancer =
                    freelancerService
                    .GetFreelancerById(
                        freelancerId
                    );

                if (freelancer == null)
                {
                    MessageBox.Show(
                        "Freelancer profile could not be found.",
                        "Profile",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                string profile =
                    "Name: " +
                    freelancer["FullName"] +

                    "\n\nEmail: " +
                    freelancer["Email"] +

                    "\n\nExpertise: " +
                    freelancer["Expertise"] +

                    "\n\nSkills: " +
                    freelancer["Skills"] +

                    "\n\nBio: " +
                    freelancer["Bio"] +

                    "\n\nInterests: " +
                    freelancer["Interests"];


                MessageBox.Show(
                    profile,
                    "My Profile",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load profile:\n" +
                    ex.Message,
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // LOGOUT BUTTON
        // =====================================================
        private void btnLogout_Click(
            object? sender,
            EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {
                Login loginForm =
                    new Login();

                loginForm.Show();

                this.Close();
            }
        }

        private void btnPortfolio_Click_1(
      object? sender,
      EventArgs e)
        {
            using PortfolioForm form =
                new PortfolioForm(freelancerId);

            form.ShowDialog();

            LoadDashboard();
        }

        // =====================================================
        // REVIEWS
        // =====================================================

        private void btnReview_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (freelancerId <= 0)
                {
                    MessageBox.Show(
                        "Freelancer profile could not be found.",
                        "Reviews",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                using FreelancerReviewsForms form =
                    new FreelancerReviewsForms(
                        freelancerId
                    );

                form.ShowDialog();


                // Refresh dashboard after returning
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open reviews:\n" +
                    ex.Message,
                    "Reviews Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // MY PROFILE
        // =====================================================

        private void btnProfile_Click_1(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (freelancerId <= 0)
                {
                    MessageBox.Show(
                        "Freelancer profile could not be found.",
                        "My Profile",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                using FreelancerMyProfileForm form =
                    new FreelancerMyProfileForm(freelancerId);

                form.ShowDialog();

                // Refresh dashboard after profile changes
                LoadDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open profile:\n" + ex.Message,
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnOngoingProjects_Click_1(
            object? sender,
            EventArgs e)
        {
            OpenOngoingProjectsForm();
        }
    }
}