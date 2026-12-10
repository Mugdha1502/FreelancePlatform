using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ProposalDetailsForm : Form
    {
        // ============================================
        // VARIABLES
        // ============================================

        private readonly int proposalId;

        // Has a value when opened by a client.
        // Null when opened by a freelancer.
        private readonly int? clientId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();

        private readonly ClientService clientService =
            new ClientService();


        // ============================================
        // CONSTRUCTOR
        // FREELANCER SIDE
        // ============================================

        public ProposalDetailsForm(int proposalId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.proposalId = proposalId;
            this.clientId = null;

            // Connect Back button
            btnBack.Click += btnBack_Click;

            // Load proposal
            LoadProposalDetails();
        }


        // ============================================
        // CONSTRUCTOR
        // CLIENT SIDE
        // ============================================

        public ProposalDetailsForm(
            int proposalId,
            int clientId)
        {
            InitializeComponent();

            this.proposalId = proposalId;
            this.clientId = clientId;

            // Connect Back button
            btnBack.Click += btnBack_Click;

            // Load proposal
            LoadProposalDetails();
        }


        // ============================================
        // LOAD PROPOSAL DETAILS
        // ============================================

        private void LoadProposalDetails()
        {
            try
            {
                DataRow? proposal;


                // ====================================
                // CLIENT SIDE
                // ====================================

                if (clientId.HasValue)
                {
                    proposal =
                        clientService.GetProposalDetails(
                            proposalId,
                            clientId.Value
                        );
                }


                // ====================================
                // FREELANCER SIDE
                // ====================================

                else
                {
                    proposal =
                        freelancerService.GetProposalDetails(
                            proposalId
                        );
                }


                // ====================================
                // PROPOSAL NOT FOUND
                // ====================================

                if (proposal == null)
                {
                    MessageBox.Show(
                        "Proposal details could not be found.",
                        "Proposal Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }


                // ====================================
                // PROJECT TITLE
                // ====================================

                if (proposal["ProjectTitle"] != DBNull.Value)
                {
                    lblProjectValue.Text =
                        proposal["ProjectTitle"]
                        .ToString() ?? "";
                }
                else
                {
                    lblProjectValue.Text =
                        "Not available";
                }


                // ====================================
                // PROPOSED AMOUNT
                // ====================================

                if (proposal["ProposedAmount"] != DBNull.Value)
                {
                    decimal amount =
                        Convert.ToDecimal(
                            proposal["ProposedAmount"]
                        );

                    lblAmountValue.Text =
                        amount.ToString(
                            "₹ #,##0.00"
                        );
                }
                else
                {
                    lblAmountValue.Text =
                        "Not available";
                }


                // ====================================
                // PROPOSAL MESSAGE
                // ====================================

                if (proposal["ProposalMessage"] != DBNull.Value)
                {
                    txtMessage.Text =
                        proposal["ProposalMessage"]
                        .ToString() ?? "";
                }
                else
                {
                    txtMessage.Text =
                        "No proposal message.";
                }


                // ====================================
                // ESTIMATED COMPLETION DATE
                // ====================================

                if (proposal["EstimatedCompletionDate"]
                    != DBNull.Value)
                {
                    DateTime estimatedCompletion =
                        Convert.ToDateTime(
                            proposal[
                                "EstimatedCompletionDate"
                            ]
                        );

                    lblEstimatedValue.Text =
                        estimatedCompletion.ToString(
                            "dd MMMM yyyy"
                        );
                }
                else
                {
                    lblEstimatedValue.Text =
                        "Not available";
                }


                // ====================================
                // SUBMISSION DATE
                // ====================================

                if (proposal["SubmissionDate"]
                    != DBNull.Value)
                {
                    DateTime submissionDate =
                        Convert.ToDateTime(
                            proposal["SubmissionDate"]
                        );

                    lblSubmissionValue.Text =
                        submissionDate.ToString(
                            "dd MMMM yyyy"
                        );
                }
                else
                {
                    lblSubmissionValue.Text =
                        "Not available";
                }


                // ====================================
                // STATUS
                // ====================================

                if (proposal["Status"] != DBNull.Value &&
                    !string.IsNullOrWhiteSpace(
                        proposal["Status"].ToString()
                    ))
                {
                    lblStatusValue.Text =
                        proposal["Status"]
                        .ToString() ?? "Pending";
                }
                else
                {
                    lblStatusValue.Text =
                        "Pending";
                }


                // ====================================
                // MESSAGE TEXTBOX SETTINGS
                // ====================================

                txtMessage.ReadOnly = true;
                txtMessage.Multiline = true;
                txtMessage.WordWrap = true;
                txtMessage.ScrollBars =
                    ScrollBars.Vertical;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load proposal details:\n"
                    + ex.Message,
                    "Proposal Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ============================================
        // BACK BUTTON
        // ============================================

        private void btnBack_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}