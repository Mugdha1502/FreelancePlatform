using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientCompletedProjectDetailsForm : Form
    {
        private readonly int assignmentId;
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();

        public ClientCompletedProjectDetailsForm(
            int assignmentId,
            int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);

            this.assignmentId = assignmentId;
            this.clientId = clientId;

            btnBack.Click += btnBack_Click;

            LoadProjectDetails();
        }

        // =====================================================
        // LOAD COMPLETED PROJECT DETAILS
        // =====================================================
        private void LoadProjectDetails()
        {
            try
            {
                DataRow? details =
                    clientService
                        .GetClientCompletedProjectDetails(
                            assignmentId,
                            clientId
                        );

                if (details == null)
                {
                    MessageBox.Show(
                        "Completed project details could not be found.",
                        "Project Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }

                txtProjectTitle.Text =
                    details["ProjectTitle"] == DBNull.Value
                        ? "-"
                        : details["ProjectTitle"].ToString();

                txtDescription.Text =
                    details["Description"] == DBNull.Value
                        ? "No description available."
                        : details["Description"].ToString();

                txtFreelancer.Text =
                    details["Freelancer"] == DBNull.Value
                        ? "-"
                        : details["Freelancer"].ToString();

                if (details["AgreedAmount"] != DBNull.Value)
                {
                    decimal amount =
                        Convert.ToDecimal(
                            details["AgreedAmount"]);

                    txtAgreedAmount.Text =
                        "₹" + amount.ToString("N2");
                }
                else
                {
                    txtAgreedAmount.Text = "-";
                }

                if (details["AssignedDate"] != DBNull.Value)
                {
                    txtAssignedDate.Text =
                        Convert.ToDateTime(
                            details["AssignedDate"])
                        .ToString("dd MMM yyyy");
                }
                else
                {
                    txtAssignedDate.Text = "-";
                }

                if (details["StartDate"] != DBNull.Value)
                {
                    txtStartDate.Text =
                        Convert.ToDateTime(
                            details["StartDate"])
                        .ToString("dd MMM yyyy");
                }
                else
                {
                    txtStartDate.Text = "-";
                }

                if (details["AgreedDeadline"] != DBNull.Value)
                {
                    txtDeadline.Text =
                        Convert.ToDateTime(
                            details["AgreedDeadline"])
                        .ToString("dd MMM yyyy");
                }
                else
                {
                    txtDeadline.Text = "-";
                }

                if (details["CompletionDate"] != DBNull.Value)
                {
                    txtCompletionDate.Text =
                        Convert.ToDateTime(
                            details["CompletionDate"])
                        .ToString("dd MMM yyyy");
                }
                else
                {
                    txtCompletionDate.Text = "-";
                }

                txtStatus.Text =
                    details["Status"] == DBNull.Value
                        ? "Completed"
                        : details["Status"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load completed project details:\n" +
                    ex.Message,
                    "Project Details Error",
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