using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class MyProjectsForm : Form
    {
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();


        // =========================================
        // CONSTRUCTOR
        // =========================================
        public MyProjectsForm(int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.clientId = clientId;

            WindowState = FormWindowState.Maximized;

            // Style table
            StyleProjectsGrid();

            // Initially show all projects
            LoadProjects("All");
        }


        // =========================================
        // LOAD PROJECTS
        // =========================================
        private void LoadProjects(string status = "All")
        {
            try
            {
                DataTable projects;

                // All projects
                if (status == "All")
                {
                    projects =
                        clientService.GetClientProjects(clientId);
                }
                else
                {
                    // Open / Ongoing / Completed
                    projects =
                        clientService.GetClientProjectsByStatus(
                            clientId,
                            status);
                }

                dgvProjects.DataSource = projects;


                // ---------------------------------
                // Hide ProjectId
                // ---------------------------------
                if (dgvProjects.Columns["ProjectId"] != null)
                {
                    dgvProjects.Columns["ProjectId"].Visible = false;
                }


                // ---------------------------------
                // Format Budget
                // ---------------------------------
                if (dgvProjects.Columns["Budget"] != null)
                {
                    dgvProjects.Columns["Budget"]
                        .DefaultCellStyle.Format = "₹ #,##0.00";
                }


                // ---------------------------------
                // Format Deadline
                // ---------------------------------
                if (dgvProjects.Columns["Deadline"] != null)
                {
                    dgvProjects.Columns["Deadline"]
                        .DefaultCellStyle.Format = "dd MMM yyyy";
                }


                // ---------------------------------
                // Column widths
                // ---------------------------------
                if (dgvProjects.Columns["Title"] != null)
                {
                    dgvProjects.Columns["Title"].FillWeight = 180;
                }

                if (dgvProjects.Columns["Budget"] != null)
                {
                    dgvProjects.Columns["Budget"].FillWeight = 90;
                }

                if (dgvProjects.Columns["Deadline"] != null)
                {
                    dgvProjects.Columns["Deadline"].FillWeight = 100;
                }

                if (dgvProjects.Columns["Status"] != null)
                {
                    dgvProjects.Columns["Status"].FillWeight = 80;
                }


                // Remove automatic row selection
                dgvProjects.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load projects:\n" + ex.Message,
                    "Project Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================
        // STYLE DATAGRIDVIEW
        // =========================================
        private void StyleProjectsGrid()
        {
            // General settings
            dgvProjects.BackgroundColor = Color.Lavender;

            dgvProjects.BorderStyle =
                BorderStyle.FixedSingle;

            dgvProjects.EnableHeadersVisualStyles = false;

            dgvProjects.RowHeadersVisible = false;

            dgvProjects.AllowUserToAddRows = false;
            dgvProjects.AllowUserToDeleteRows = false;
            dgvProjects.AllowUserToResizeRows = false;

            dgvProjects.ReadOnly = true;

            dgvProjects.MultiSelect = false;

            dgvProjects.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProjects.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;


            // =====================================
            // COLUMN HEADER
            // =====================================

            dgvProjects.ColumnHeadersDefaultCellStyle.BackColor =
                Color.DarkSlateBlue;

            dgvProjects.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvProjects.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Times New Roman",
                    14,
                    FontStyle.Bold
                );

            dgvProjects.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvProjects.ColumnHeadersHeight = 45;


            // =====================================
            // NORMAL ROWS
            // =====================================

            dgvProjects.DefaultCellStyle.BackColor =
                Color.Lavender;

            dgvProjects.DefaultCellStyle.ForeColor =
                Color.DarkBlue;

            dgvProjects.DefaultCellStyle.Font =
                new Font(
                    "Times New Roman",
                    12,
                    FontStyle.Regular
                );

            dgvProjects.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // =====================================
            // SELECTED ROW
            // =====================================

            dgvProjects.DefaultCellStyle.SelectionBackColor =
                Color.MediumPurple;

            dgvProjects.DefaultCellStyle.SelectionForeColor =
                Color.White;


            // Row height
            dgvProjects.RowTemplate.Height = 45;


            // Grid lines
            dgvProjects.GridColor =
                Color.MediumPurple;

            dgvProjects.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
        }


        // =========================================
        // ALL FILTER
        // =========================================
        private void btnAll_Click(
            object sender,
            EventArgs e)
        {
            LoadProjects("All");
        }


        // =========================================
        // OPEN FILTER
        // =========================================
        private void btnOpen_Click(
            object sender,
            EventArgs e)
        {
            LoadProjects("Open");
        }


        // =========================================
        // ONGOING FILTER
        // =========================================
        private void btnOngoing_Click(
            object sender,
            EventArgs e)
        {
            LoadProjects("Ongoing");
        }


        // =========================================
        // COMPLETED FILTER
        // =========================================
        private void btnCompleted_Click(
            object sender,
            EventArgs e)
        {
            LoadProjects("Completed");
        }


        // =========================================
        // GET SELECTED PROJECT ID
        // =========================================
        private int? GetSelectedProjectId()
        {
            if (dgvProjects.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a project first.",
                    "No Project Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return null;
            }


            // Make sure ProjectId column exists
            if (!dgvProjects.Columns.Contains("ProjectId"))
            {
                MessageBox.Show(
                    "Project ID could not be found.",
                    "Project Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return null;
            }


            object? value =
                dgvProjects.SelectedRows[0]
                    .Cells["ProjectId"].Value;


            if (value == null ||
                value == DBNull.Value)
            {
                MessageBox.Show(
                    "Invalid project selected.",
                    "Project Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return null;
            }


            return Convert.ToInt32(value);
        }


        // =========================================
        // VIEW PROJECT DETAILS
        // =========================================
        private void btnViewDetails_Click(
            object sender,
            EventArgs e)
        {
            int? projectId = GetSelectedProjectId();

            if (projectId == null)
            {
                return;
            }


            using ProjectDetailsForm detailsForm =
                new ProjectDetailsForm(
                    projectId.Value,
                    clientId
                );

            detailsForm.ShowDialog();
        }


        // =========================================
        // EDIT PROJECT
        // =========================================
        private void btnEdit_Click(
            object sender,
            EventArgs e)
        {
            int? projectId = GetSelectedProjectId();

            if (projectId == null)
            {
                return;
            }


            using EditProjectForm editForm =
                new EditProjectForm(
                    projectId.Value,
                    clientId
                );

            DialogResult result =
                editForm.ShowDialog();


            // If project was updated successfully
            if (result == DialogResult.OK)
            {
                // Refresh project table
                LoadProjects("All");
            }
        }


        // =========================================
        // DELETE PROJECT
        // =========================================
        private void btnDelete_Click(
            object sender,
            EventArgs e)
        {
            int? projectId = GetSelectedProjectId();

            if (projectId == null)
            {
                return;
            }


            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to delete this project?",
                    "Delete Project",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );


            if (result != DialogResult.Yes)
            {
                return;
            }


            try
            {
                bool deleted =
                    clientService.DeleteProject(
                        projectId.Value,
                        clientId
                    );


                if (deleted)
                {
                    MessageBox.Show(
                        "Project deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );


                    // Refresh project table
                    LoadProjects("All");
                }
                else
                {
                    MessageBox.Show(
                        "Project could not be deleted.",
                        "Delete Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete project:\n" +
                    ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================
        // BACK
        // =========================================
        private void btnBack_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}