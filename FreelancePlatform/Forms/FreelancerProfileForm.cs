using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class FreelancerProfileForm : Form
    {
        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // ---------------------------------------------
        // Constructor
        // ---------------------------------------------
        public FreelancerProfileForm(int freelancerId)
        {
            InitializeComponent();

            FormStyleHelper.ApplyStyle(this);

            this.freelancerId = freelancerId;

            LoadFreelancerProfile();
        }


        // ---------------------------------------------
        // Load freelancer information
        // ---------------------------------------------
        private void LoadFreelancerProfile()
        {
            try
            {
                DataRow? freelancer =
                    freelancerService.GetFreelancerById(freelancerId);

                if (freelancer == null)
                {
                    MessageBox.Show(
                        "Freelancer profile could not be found.",
                        "Profile Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }


                // Full Name
                lblFullNameValue.Text =
                    freelancer["FullName"]?.ToString() ?? "-";


                // Email
                lblEmailValue.Text =
                    freelancer["Email"]?.ToString() ?? "-";


                // Bio
                string bio =
                    freelancer["Bio"]?.ToString() ?? "";

                lblBioValue.Text =
                    string.IsNullOrWhiteSpace(bio)
                    ? "Not provided"
                    : bio;


                // Expertise
                string expertise =
                    freelancer["Expertise"]?.ToString() ?? "";

                lblExpertiseValue.Text =
                    string.IsNullOrWhiteSpace(expertise)
                    ? "Not provided"
                    : expertise;


                // Interests
                string interests =
                    freelancer["Interests"]?.ToString() ?? "";

                lblInterestsValue.Text =
                    string.IsNullOrWhiteSpace(interests)
                    ? "Not provided"
                    : interests;


                // Skills
                string skills =
                    freelancer["Skills"]?.ToString() ?? "";

                lblSkillValue.Text =
                    string.IsNullOrWhiteSpace(skills)
                    ? "No skills added"
                    : skills;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load freelancer profile:\n" +
                    ex.Message,
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ---------------------------------------------
        // Back
        // ---------------------------------------------
        private void btnBack_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}