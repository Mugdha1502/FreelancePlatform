using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class PostProjectForm : Form
    {
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();


        public PostProjectForm(int clientId)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.clientId = clientId;

            dtpDeadline.MinDate =
                DateTime.Today.AddDays(1);

            dtpDeadline.Value =
                DateTime.Today.AddDays(1);

            LoadSkills();
        }


        // =====================================================
        // LOAD SKILLS FROM DATABASE
        // =====================================================
        private void LoadSkills()
        {
            try
            {
                DataTable skills =
                    clientService.GetAllSkills();

                clbSkills.DataSource = skills;

                clbSkills.DisplayMember =
                    "SkillName";

                clbSkills.ValueMember =
                    "SkillId";

                clbSkills.ClearSelected();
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
        // CANCEL
        // =====================================================
        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }


        // =====================================================
        // POST PROJECT
        // =====================================================
        private void btnPostProject_Click(
            object sender,
            EventArgs e)
        {
            // -----------------------------------------
            // 1. Validate Project Title
            // -----------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtProjectTitle.Text))
            {
                MessageBox.Show(
                    "Please enter the project title.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtProjectTitle.Focus();
                return;
            }


            // -----------------------------------------
            // 2. Validate Description
            // -----------------------------------------
            if (string.IsNullOrWhiteSpace(
                rtbDescription.Text))
            {
                MessageBox.Show(
                    "Please enter the project description.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                rtbDescription.Focus();
                return;
            }


            // -----------------------------------------
            // 3. Validate Budget
            // -----------------------------------------
            if (string.IsNullOrWhiteSpace(
                txtBudget.Text))
            {
                MessageBox.Show(
                    "Please enter the project budget.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtBudget.Focus();
                return;
            }


            // -----------------------------------------
            // 4. Validate Numeric Budget
            // -----------------------------------------
            if (!decimal.TryParse(
                txtBudget.Text.Trim(),
                out decimal budget))
            {
                MessageBox.Show(
                    "Please enter a valid numeric budget.",
                    "Invalid Budget",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtBudget.Focus();
                txtBudget.SelectAll();

                return;
            }


            // -----------------------------------------
            // 5. Budget Must Be Greater Than Zero
            // -----------------------------------------
            if (budget <= 0)
            {
                MessageBox.Show(
                    "Budget must be greater than 0.",
                    "Invalid Budget",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtBudget.Focus();
                txtBudget.SelectAll();

                return;
            }


            // -----------------------------------------
            // 6. Validate Deadline
            // -----------------------------------------
            if (dtpDeadline.Value.Date <=
                DateTime.Today)
            {
                MessageBox.Show(
                    "Please select a future deadline.",
                    "Invalid Deadline",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                dtpDeadline.Focus();

                return;
            }


            // -----------------------------------------
            // 7. Validate Required Skills
            // -----------------------------------------
            if (clbSkills.CheckedItems.Count == 0)
            {
                MessageBox.Show(
                    "Please select at least one required skill.",
                    "Required Skills",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                clbSkills.Focus();

                return;
            }


            // -----------------------------------------
            // 8. Get Project Values
            // -----------------------------------------
            string title =
                txtProjectTitle.Text.Trim();

            string description =
                rtbDescription.Text.Trim();

            DateTime deadline =
                dtpDeadline.Value.Date;


            // -----------------------------------------
            // 9. Get Selected Skill IDs
            // -----------------------------------------
            List<int> selectedSkillIds =
                new List<int>();

            foreach (object checkedItem
                in clbSkills.CheckedItems)
            {
                if (checkedItem is DataRowView row)
                {
                    int skillId =
                        Convert.ToInt32(
                            row["SkillId"]);

                    selectedSkillIds.Add(
                        skillId);
                }
            }


            // -----------------------------------------
            // 10. Save Project + Required Skills
            // -----------------------------------------
            try
            {
                int projectId =
                    clientService.CreateProjectWithSkills(
                        clientId,
                        title,
                        description,
                        budget,
                        deadline,
                        selectedSkillIds
                    );

                if (projectId <= 0)
                {
                    MessageBox.Show(
                        "The project could not be created.",
                        "Project Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }


                MessageBox.Show(
                    "Project posted successfully!",
                    "Project Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );


                // Tell ClientDashboard something changed
                this.DialogResult =
                    DialogResult.OK;

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to post project:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}