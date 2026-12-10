using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using FreelancePlatform.Data;
using FreelancePlatform.Helpers;
using System.Data.SQLite;

namespace FreelancePlatform.Forms
{
    public partial class FreelancerCompletedProjectsForm : Form
    {
        // =====================================================
        // FIELDS
        // =====================================================
        private readonly int freelancerId;

        private readonly Database database = new Database();

        private static readonly CultureInfo IndianCulture =
            new CultureInfo("en-IN");


        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public FreelancerCompletedProjectsForm(int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.freelancerId = freelancerId;

            // Columns are created in the Designer
            dgvCompletedProjects.AutoGenerateColumns = false;

            // Events
            btnViewDetails.Click += btnViewDetails_Click;
            btnBack.Click += btnBack_Click;
            dgvCompletedProjects.CellDoubleClick += dgvCompletedProjects_CellDoubleClick;

            LoadCompletedProjects();
        }


        // =====================================================
        // LOAD COMPLETED PROJECTS
        // =====================================================
        private void LoadCompletedProjects()
        {
            try
            {
                DataTable projects = GetCompletedProjects();

                dgvCompletedProjects.Rows.Clear();

                foreach (DataRow row in projects.Rows)
                {
                    dgvCompletedProjects.Rows.Add(
                        row["AssignmentId"],
                        row["ProjectId"],
                        row["Title"],
                        row["Client"],
                        FormatAmount(row["AgreedAmount"]),
                        FormatDate(row["StartDate"]),
                        FormatDate(row["CompletionDate"])
                    );
                }

                dgvCompletedProjects.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load completed projects:\n" + ex.Message,
                    "Completed Projects",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // DATABASE — completed projects of this freelancer
        // =====================================================
        private DataTable GetCompletedProjects()
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
                SELECT
                    PA.AssignmentId,
                    P.ProjectId,
                    P.Title,
                    U.FullName AS Client,
                    PA.AgreedAmount,
                    PA.StartDate,
                    PA.CompletionDate

                FROM ProjectAssignments PA

                INNER JOIN Projects P
                    ON PA.ProjectId = P.ProjectId

                INNER JOIN Clients C
                    ON P.ClientId = C.ClientId

                INNER JOIN Users U
                    ON C.UserId = U.UserId

                WHERE
                    PA.FreelancerId = @FreelancerId
                    AND PA.Status = 'Completed'

                ORDER BY
                    PA.CompletionDate DESC;
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            return table;
        }


        // =====================================================
        // GET SELECTED ASSIGNMENT
        // =====================================================
        private int? GetSelectedAssignmentId()
        {
            if (dgvCompletedProjects.CurrentRow == null)
                return null;

            object? value =
                dgvCompletedProjects.CurrentRow.Cells["colAssignmentId"].Value;

            if (value == null || value == DBNull.Value)
                return null;

            return Convert.ToInt32(value);
        }


        // =====================================================
        // OPEN DETAILS
        // =====================================================
        private void OpenDetails()
        {
            int? assignmentId = GetSelectedAssignmentId();

            if (!assignmentId.HasValue)
            {
                MessageBox.Show(
                    "Please select a completed project to view.",
                    "Select Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using FreelancerCompletedProjectDetailsForm form =
                new FreelancerCompletedProjectDetailsForm(
                    assignmentId.Value,
                    freelancerId);

            form.ShowDialog();
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            OpenDetails();
        }

        private void dgvCompletedProjects_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Ignore double-clicks on the header row
            if (e.RowIndex >= 0)
                OpenDetails();
        }


        // =====================================================
        // BACK
        // =====================================================
        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }


        // =====================================================
        // FORMATTING
        // =====================================================
        private static string FormatAmount(object value)
        {
            if (value == null || value == DBNull.Value)
                return "-";

            decimal amount = Convert.ToDecimal(value);
            return "₹ " + amount.ToString("#,##0.00", IndianCulture);
        }

        private static string FormatDate(object value)
        {
            if (value == null || value == DBNull.Value)
                return "-";

            return Convert.ToDateTime(value).ToString("dd MMM yyyy");
        }
    }
}
