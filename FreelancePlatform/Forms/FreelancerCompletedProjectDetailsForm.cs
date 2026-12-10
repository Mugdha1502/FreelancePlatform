using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using FreelancePlatform.Data;
using FreelancePlatform.Helpers;
using System.Data.SQLite;

namespace FreelancePlatform.Forms
{
    public partial class FreelancerCompletedProjectDetailsForm : Form
    {
        // =====================================================
        // FIELDS
        // =====================================================
        private readonly int assignmentId;
        private readonly int freelancerId;

        private readonly Database database = new Database();

        private static readonly CultureInfo IndianCulture =
            new CultureInfo("en-IN");


        // =====================================================
        // CONSTRUCTOR
        // =====================================================
        public FreelancerCompletedProjectDetailsForm(
            int assignmentId,
            int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.assignmentId = assignmentId;
            this.freelancerId = freelancerId;

            btnBack.Click += btnBack_Click;

            LoadProjectDetails();
        }


        // =====================================================
        // LOAD DETAILS
        // =====================================================
        private void LoadProjectDetails()
        {
            try
            {
                DataRow? project = GetCompletedProjectDetails();

                if (project == null)
                {
                    MessageBox.Show(
                        "Completed project details could not be found.",
                        "Completed Project",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                lblProjectTitleValue.Text = TextOf(project["ProjectTitle"]);
                lblClientNameValue.Text = TextOf(project["ClientName"]);
                lblDescriptionValue.Text = TextOf(project["Description"]);
                lblAgreedAmountValue.Text = FormatAmount(project["AgreedAmount"]);
                lblAssignedDateValue.Text = FormatDate(project["AssignedDate"]);
                lblStartDateValue.Text = FormatDate(project["StartDate"]);
                lblAgreedDeadlineValue.Text = FormatDate(project["AgreedDeadline"]);
                lblCompletionDateValue.Text = FormatDate(project["CompletionDate"]);
                lblStatusValue.Text = TextOf(project["Status"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load project details:\n" + ex.Message,
                    "Completed Project",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // DATABASE — one completed assignment of this freelancer
        // =====================================================
        private DataRow? GetCompletedProjectDetails()
        {
            DataTable table = new DataTable();

            using SQLiteConnection connection =
                database.GetConnection();

            string query = @"
                SELECT
                    PA.AssignmentId,
                    P.Title AS ProjectTitle,
                    U.FullName AS ClientName,
                    P.Description,
                    PA.AgreedAmount,
                    PA.AssignedDate,
                    PA.StartDate,
                    PA.AgreedDeadline,
                    PA.CompletionDate,
                    PA.Status

                FROM ProjectAssignments PA

                INNER JOIN Projects P
                    ON PA.ProjectId = P.ProjectId

                INNER JOIN Clients C
                    ON P.ClientId = C.ClientId

                INNER JOIN Users U
                    ON C.UserId = U.UserId

                WHERE
                    PA.AssignmentId = @AssignmentId
                    AND PA.FreelancerId = @FreelancerId
                    AND PA.Status = 'Completed';
            ";

            using SQLiteCommand command =
                new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AssignmentId",
                assignmentId);

            command.Parameters.AddWithValue(
                "@FreelancerId",
                freelancerId);

            using SQLiteDataAdapter adapter =
                new SQLiteDataAdapter(command);

            adapter.Fill(table);

            if (table.Rows.Count == 0)
                return null;

            return table.Rows[0];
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
        private static string TextOf(object value)
        {
            if (value == null || value == DBNull.Value)
                return "-";

            string text = Convert.ToString(value) ?? "";
            return text.Trim().Length == 0 ? "-" : text.Trim();
        }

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

            return Convert.ToDateTime(value).ToString("dd MMMM yyyy");
        }
    }
}
