using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class AvailableProjectsForm : Form
    {
        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public AvailableProjectsForm(
            int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.freelancerId =
                freelancerId;


            // -------------------------------------------------
            // COMBOBOX SETTINGS
            // -------------------------------------------------
            cmbProjectFilter.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbProjectFilter.Items.Clear();

            cmbProjectFilter.Items.Add(
                "Recommended for Me"
            );

            cmbProjectFilter.Items.Add(
                "All Projects"
            );


            // -------------------------------------------------
            // CONNECT EVENTS
            // -------------------------------------------------
            btnSearch.Click +=
                btnSearch_Click;

            btnViewDetails.Click +=
                btnViewDetails_Click;

            btnBack.Click +=
                btnBack_Click;

            cmbProjectFilter.SelectedIndexChanged +=
                cmbProjectFilter_SelectedIndexChanged;

            dgvProjects.CellDoubleClick +=
                dgvProjects_CellDoubleClick;


            // -------------------------------------------------
            // DEFAULT FILTER
            // -------------------------------------------------
            cmbProjectFilter.SelectedIndex = 0;
        }


        // =====================================================
        // LOAD PROJECTS ACCORDING TO CURRENT FILTER
        // =====================================================
        private void LoadProjects()
        {
            try
            {
                DataTable projects;


                // ---------------------------------------------
                // RECOMMENDED FOR ME
                // ---------------------------------------------
                if (cmbProjectFilter.SelectedIndex == 0)
                {
                    projects =
                        freelancerService
                        .GetMatchingProjects(
                            freelancerId
                        );
                }


                // ---------------------------------------------
                // ALL PROJECTS
                // ---------------------------------------------
                else
                {
                    projects =
                        freelancerService
                        .GetAvailableProjects(
                            freelancerId
                        );
                }


                DisplayProjects(
                    projects
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load available projects:\n" +
                    ex.Message,
                    "Project Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // FILTER CHANGED
        // =====================================================
        private void cmbProjectFilter_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            txtSearch.Clear();

            LoadProjects();
        }


        // =====================================================
        // DISPLAY PROJECTS
        // =====================================================
        private void DisplayProjects(
            DataTable projects)
        {
            dgvProjects.Rows.Clear();


            foreach (DataRow row in projects.Rows)
            {
                string requiredSkills =
                    "No skills specified";


                if (projects.Columns.Contains(
                        "RequiredSkills") &&
                    row["RequiredSkills"] != DBNull.Value)
                {
                    requiredSkills =
                        row["RequiredSkills"]
                        .ToString()
                        ?? "No skills specified";
                }


                int matchingSkills = 0;

                if (projects.Columns.Contains(
                        "MatchingSkills") &&
                    row["MatchingSkills"] != DBNull.Value)
                {
                    matchingSkills =
                        Convert.ToInt32(
                            row["MatchingSkills"]
                        );
                }


                int requiredSkillCount = 0;

                if (projects.Columns.Contains(
                        "RequiredSkillCount") &&
                    row["RequiredSkillCount"] != DBNull.Value)
                {
                    requiredSkillCount =
                        Convert.ToInt32(
                            row["RequiredSkillCount"]
                        );
                }


                string skillMatch =
                    matchingSkills +
                    " / " +
                    requiredSkillCount;


                // -------------------------------------------------
                // ADD ROW
                // -------------------------------------------------
                int rowIndex =
                    dgvProjects.Rows.Add();


                DataGridViewRow gridRow =
                    dgvProjects.Rows[rowIndex];


                gridRow.Cells["colTitle"].Value =
                    row["Title"];

                gridRow.Cells["colProjectId"].Value =
                    row["ProjectId"];

                gridRow.Cells["colDescription"].Value =
                    row["Description"];


                // NEW
                gridRow.Cells["colRequiredSkill"].Value =
                    requiredSkills;


                // NEW
                gridRow.Cells["colSkillMatched"].Value =
                    skillMatch;


                gridRow.Cells["colBudget"].Value =
                    Convert.ToDecimal(
                        row["Budget"]
                    ).ToString(
                        "₹ #,##0.00"
                    );


                gridRow.Cells["colDeadline"].Value =
                    Convert.ToDateTime(
                        row["Deadline"]
                    ).ToString(
                        "dd MMM yyyy"
                    );


                gridRow.Cells["colDatePosted"].Value =
                    Convert.ToDateTime(
                        row["DatePosted"]
                    ).ToString(
                        "dd MMM yyyy"
                    );
            }


            dgvProjects.ClearSelection();
        }


        // =====================================================
        // SEARCH
        // =====================================================
        private void btnSearch_Click(
            object? sender,
            EventArgs e)
        {
            string searchText =
                txtSearch.Text.Trim();


            if (string.IsNullOrWhiteSpace(
                searchText))
            {
                MessageBox.Show(
                    "Please enter a project title or description to search.",
                    "Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtSearch.Focus();

                return;
            }


            try
            {
                DataTable projects;


                // ---------------------------------------------
                // SEARCH RECOMMENDED PROJECTS
                // ---------------------------------------------
                if (cmbProjectFilter.SelectedIndex == 0)
                {
                    projects =
                        freelancerService
                        .SearchMatchingProjects(
                            freelancerId,
                            searchText
                        );
                }


                // ---------------------------------------------
                // SEARCH ALL PROJECTS
                // ---------------------------------------------
                else
                {
                    projects =
                        freelancerService
                        .SearchAvailableProjects(
                            freelancerId,
                            searchText
                        );
                }


                DisplayProjects(
                    projects
                );


                if (projects.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No matching available projects were found.",
                        "Search Result",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to search projects:\n" +
                    ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // VIEW DETAILS
        // =====================================================
        private void btnViewDetails_Click(
            object? sender,
            EventArgs e)
        {
            OpenSelectedProject();
        }


        // =====================================================
        // DOUBLE CLICK PROJECT
        // =====================================================
        private void dgvProjects_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvProjects
                    .Rows[e.RowIndex]
                    .Selected = true;

                OpenSelectedProject();
            }
        }


        // =====================================================
        // OPEN SELECTED PROJECT
        // =====================================================
        private void OpenSelectedProject()
        {
            if (dgvProjects.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a project first.",
                    "Select Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            try
            {
                DataGridViewRow selectedRow =
                    dgvProjects.SelectedRows[0];


                object? projectIdValue =
                    selectedRow
                    .Cells["colProjectId"]
                    .Value;


                if (projectIdValue == null ||
                    projectIdValue == DBNull.Value)
                {
                    MessageBox.Show(
                        "Unable to identify the selected project.",
                        "Project Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }


                int projectId =
                    Convert.ToInt32(
                        projectIdValue
                    );


                ProjectViewDetailsForm detailsForm =
                    new ProjectViewDetailsForm(
                        projectId,
                        freelancerId
                    );


                detailsForm.ShowDialog();


                // Refresh using current filter
                LoadProjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open project details:\n" +
                    ex.Message,
                    "Project Error",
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