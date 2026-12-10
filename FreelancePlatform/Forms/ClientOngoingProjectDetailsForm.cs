using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientOngoingProjectDetailsForm : Form
    {
        // =====================================================
        // FIELDS
        // =====================================================

        private readonly int assignmentId;
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public ClientOngoingProjectDetailsForm(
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
        // LOAD PROJECT DETAILS
        // =====================================================

        private void LoadProjectDetails()
        {
            try
            {
                DataRow? details =
                    clientService.GetClientOngoingProjectDetails(
                        assignmentId,
                        clientId
                    );


                if (details == null)
                {
                    MessageBox.Show(
                        "Ongoing project details could not be found.",
                        "Project Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();

                    return;
                }


                // =============================================
                // PROJECT TITLE
                // =============================================

                txtProjectTitle.Text =
                    details["ProjectTitle"] == DBNull.Value
                        ? "-"
                        : details["ProjectTitle"].ToString();


                // =============================================
                // DESCRIPTION
                // =============================================

                txtDescription.Text =
                    details["Description"] == DBNull.Value
                        ? "No description available."
                        : details["Description"].ToString();


                // =============================================
                // FREELANCER
                // =============================================

                txtFreelancer.Text =
                    details["Freelancer"] == DBNull.Value
                        ? "-"
                        : details["Freelancer"].ToString();


                // =============================================
                // FREELANCER EMAIL
                // =============================================

                txtEmail.Text =
                    details["FreelancerEmail"] == DBNull.Value
                        ? "-"
                        : details["FreelancerEmail"].ToString();


                // =============================================
                // AGREED AMOUNT
                // =============================================

                if (details["AgreedAmount"] != DBNull.Value)
                {
                    decimal amount =
                        Convert.ToDecimal(
                            details["AgreedAmount"]
                        );

                    txtAgreedAmount.Text =
                        "₹" + amount.ToString("N2");
                }
                else
                {
                    txtAgreedAmount.Text = "-";
                }


                // =============================================
                // ASSIGNED DATE
                // =============================================

                if (details["AssignedDate"] != DBNull.Value)
                {
                    DateTime assignedDate =
                        Convert.ToDateTime(
                            details["AssignedDate"]
                        );

                    txtAssignedDate.Text =
                        assignedDate.ToString(
                            "dd MMM yyyy"
                        );
                }
                else
                {
                    txtAssignedDate.Text = "-";
                }


                // =============================================
                // START DATE
                // =============================================

                if (details["StartDate"] != DBNull.Value)
                {
                    DateTime startDate =
                        Convert.ToDateTime(
                            details["StartDate"]
                        );

                    txtStartDate.Text =
                        startDate.ToString(
                            "dd MMM yyyy"
                        );
                }
                else
                {
                    txtStartDate.Text = "-";
                }


                // =============================================
                // DEADLINE
                // =============================================

                if (details["AgreedDeadline"] != DBNull.Value)
                {
                    DateTime deadline =
                        Convert.ToDateTime(
                            details["AgreedDeadline"]
                        );

                    txtDeadline.Text =
                        deadline.ToString(
                            "dd MMM yyyy"
                        );
                }
                else
                {
                    txtDeadline.Text = "-";
                }


                // =============================================
                // PROGRESS
                // =============================================

                if (details["ProgressPercentage"] != DBNull.Value)
                {
                    int progress =
                        Convert.ToInt32(
                            details["ProgressPercentage"]
                        );

                    txtProgress.Text =
                        progress + "%";
                }
                else
                {
                    txtProgress.Text = "0%";
                }


                // =============================================
                // STATUS
                // =============================================

                txtStatus.Text =
                    details["Status"] == DBNull.Value
                        ? "Ongoing"
                        : details["Status"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load ongoing project details:\n" +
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