using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class FreelancerMyProfileForm : Form
    {
        // =====================================================
        // FIELDS
        // =====================================================

        private readonly int freelancerId;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public FreelancerMyProfileForm(int freelancerId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.freelancerId = freelancerId;

            // Connect button events
            btnSave.Click += btnSave_Click;
            btnBack.Click += btnBack_Click;

            // Load profile and skills
            LoadProfile();
        }


        // =====================================================
        // LOAD PROFILE
        // =====================================================

        private void LoadProfile()
        {
            try
            {
                // -------------------------------------------------
                // GET FREELANCER PROFILE
                // -------------------------------------------------

                DataRow? freelancer =
                    freelancerService.GetFreelancerById(
                        freelancerId
                    );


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


                // -------------------------------------------------
                // FULL NAME
                // -------------------------------------------------

                txtFullName.Text =
                    freelancer["FullName"] == DBNull.Value
                        ? ""
                        : freelancer["FullName"]?.ToString() ?? "";


                // -------------------------------------------------
                // EMAIL
                // -------------------------------------------------

                txtEmail.Text =
                    freelancer["Email"] == DBNull.Value
                        ? ""
                        : freelancer["Email"]?.ToString() ?? "";


                // -------------------------------------------------
                // BIO
                // -------------------------------------------------

                txtBio.Text =
                    freelancer["Bio"] == DBNull.Value
                        ? ""
                        : freelancer["Bio"]?.ToString() ?? "";


                // -------------------------------------------------
                // EXPERTISE
                // -------------------------------------------------

                txtExpertise.Text =
                    freelancer["Expertise"] == DBNull.Value
                        ? ""
                        : freelancer["Expertise"]?.ToString() ?? "";


                // -------------------------------------------------
                // INTERESTS
                // -------------------------------------------------

                txtInterests.Text =
                    freelancer["Interests"] == DBNull.Value
                        ? ""
                        : freelancer["Interests"]?.ToString() ?? "";


                // -------------------------------------------------
                // LOAD SKILLS
                // -------------------------------------------------

                LoadSkills();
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


        // =====================================================
        // LOAD ALL SKILLS AND CHECK EXISTING SKILLS
        // =====================================================

        private void LoadSkills()
        {
            try
            {
                // -------------------------------------------------
                // GET ALL AVAILABLE SKILLS
                // -------------------------------------------------

                DataTable allSkills =
                    freelancerService.GetAllSkills();


                // -------------------------------------------------
                // GET THIS FREELANCER'S CURRENT SKILLS
                // -------------------------------------------------

                DataTable freelancerSkills =
                    freelancerService.GetFreelancerSkills(
                        freelancerId
                    );


                // -------------------------------------------------
                // STORE CURRENT SKILL IDS
                // -------------------------------------------------

                HashSet<int> selectedSkillIds =
                    new HashSet<int>();


                foreach (DataRow row in freelancerSkills.Rows)
                {
                    selectedSkillIds.Add(
                        Convert.ToInt32(
                            row["SkillId"]
                        )
                    );
                }


                // -------------------------------------------------
                // CLEAR OLD ITEMS
                // -------------------------------------------------

                clbSkills.Items.Clear();


                // -------------------------------------------------
                // ADD ALL SKILLS
                // -------------------------------------------------

                foreach (DataRow row in allSkills.Rows)
                {
                    int skillId =
                        Convert.ToInt32(
                            row["SkillId"]
                        );

                    string skillName =
                        row["SkillName"]?.ToString()
                        ?? "";


                    // DataRowView is easier when using DataSource,
                    // but here we need the SkillId as well.
                    SkillListItem skillItem =
                        new SkillListItem(
                            skillId,
                            skillName
                        );


                    int index =
                        clbSkills.Items.Add(
                            skillItem
                        );


                    // Check skill if freelancer already has it
                    if (selectedSkillIds.Contains(skillId))
                    {
                        clbSkills.SetItemChecked(
                            index,
                            true
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load skills:\n" +
                    ex.Message,
                    "Skills Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =====================================================
        // SAVE PROFILE
        // =====================================================

        private void btnSave_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                // -------------------------------------------------
                // GET FORM VALUES
                // -------------------------------------------------

                string bio =
                    txtBio.Text.Trim();

                string expertise =
                    txtExpertise.Text.Trim();

                string interests =
                    txtInterests.Text.Trim();


                // =================================================
                // VALIDATION
                // =================================================

                if (string.IsNullOrWhiteSpace(bio))
                {
                    MessageBox.Show(
                        "Please enter your bio.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtBio.Focus();

                    return;
                }


                if (string.IsNullOrWhiteSpace(expertise))
                {
                    MessageBox.Show(
                        "Please enter your expertise.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtExpertise.Focus();

                    return;
                }


                if (string.IsNullOrWhiteSpace(interests))
                {
                    MessageBox.Show(
                        "Please enter your interests.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtInterests.Focus();

                    return;
                }


                // -------------------------------------------------
                // GET SELECTED SKILLS
                // -------------------------------------------------

                List<int> selectedSkillIds =
                    new List<int>();


                foreach (object checkedItem
                    in clbSkills.CheckedItems)
                {
                    if (checkedItem is SkillListItem skill)
                    {
                        selectedSkillIds.Add(
                            skill.SkillId
                        );
                    }
                }


                // -------------------------------------------------
                // REQUIRE AT LEAST ONE SKILL
                // -------------------------------------------------

                if (selectedSkillIds.Count == 0)
                {
                    MessageBox.Show(
                        "Please select at least one skill.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // =================================================
                // UPDATE PROFILE + SKILLS
                // =================================================

                bool updated =
                    freelancerService.UpdateProfileAndSkills(
                        freelancerId,
                        bio,
                        expertise,
                        interests,
                        selectedSkillIds
                    );


                // -------------------------------------------------
                // CHECK RESULT
                // -------------------------------------------------

                if (!updated)
                {
                    MessageBox.Show(
                        "The profile could not be updated.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // -------------------------------------------------
                // SUCCESS
                // -------------------------------------------------

                MessageBox.Show(
                    "Profile updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );


                // Reload information from database
                LoadProfile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update profile:\n" +
                    ex.Message,
                    "Profile Error",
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


        // =====================================================
        // TEXT CHANGED
        // =====================================================
        // Your Designer currently connects this event.
        // It can remain empty.
        // =====================================================

        private void txtInterests_TextChanged(
            object sender,
            EventArgs e)
        {
        }


        // =====================================================
        // SKILL LIST ITEM
        // =====================================================
        // Keeps SkillId internally while displaying SkillName.
        // =====================================================

        private class SkillListItem
        {
            public int SkillId { get; }

            public string SkillName { get; }


            public SkillListItem(
                int skillId,
                string skillName)
            {
                SkillId = skillId;
                SkillName = skillName;
            }


            public override string ToString()
            {
                return SkillName;
            }
        }
    }
}