using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class FreelancersForm : Form
    {
        private readonly int userId;
        private readonly string fullName;

        private readonly FreelancerService freelancerService =
            new FreelancerService();


        public FreelancersForm(int userId, string fullName)
        {
            InitializeComponent();
            FormStyleHelper.ApplyStyle(this);


            this.userId = userId;
            this.fullName = fullName;

            LoadFreelancers();
            StyleFreelancersGrid();
        }


        // ------------------------------------------------
        // Load all freelancers
        // ------------------------------------------------
        private void LoadFreelancers()
        {
            try
            {
                dgvFreelancers.DataSource =
                    freelancerService.GetAllFreelancers();

                // Hide FreelancerId
                if (dgvFreelancers.Columns["FreelancerId"] != null)
                {
                    dgvFreelancers.Columns["FreelancerId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load freelancers:\n" + ex.Message,
                    "Freelancer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // ------------------------------------------------
        // Search
        // ------------------------------------------------
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    MessageBox.Show(
                        "Please enter a freelancer name, expertise, or skill.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                dgvFreelancers.DataSource =
                    freelancerService.SearchFreelancers(searchText);

                if (dgvFreelancers.Columns["FreelancerId"] != null)
                {
                    dgvFreelancers.Columns["FreelancerId"].Visible = false;
                }

                if (dgvFreelancers.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No freelancers found.",
                        "Search Result",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to search freelancers:\n" + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ------------------------------------------------
        // Show all
        // ------------------------------------------------
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadFreelancers();
        }


        // ------------------------------------------------
        // View selected freelancer
        // ------------------------------------------------
        private void btnViewProfile_Click(
      object sender,
      EventArgs e)
        {
            if (dgvFreelancers.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a freelancer first.",
                    "No Freelancer Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int freelancerId = Convert.ToInt32(
                dgvFreelancers
                    .CurrentRow
                    .Cells["FreelancerId"]
                    .Value
            );

            using FreelancerProfileForm profileForm =
                new FreelancerProfileForm(freelancerId);

            profileForm.ShowDialog();
        }


        // ------------------------------------------------
        // Back
        // ------------------------------------------------
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // ------------------------------------------------
        // Style DataGridView
        // ------------------------------------------------
        private void StyleFreelancersGrid()
        {
            dgvFreelancers.BackgroundColor = Color.Lavender;

            dgvFreelancers.BorderStyle =
                BorderStyle.FixedSingle;

            dgvFreelancers.EnableHeadersVisualStyles = false;

            dgvFreelancers.RowHeadersVisible = false;

            dgvFreelancers.AllowUserToAddRows = false;
            dgvFreelancers.AllowUserToDeleteRows = false;
            dgvFreelancers.AllowUserToResizeRows = false;

            dgvFreelancers.ReadOnly = true;

            dgvFreelancers.MultiSelect = false;

            dgvFreelancers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvFreelancers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;


            // HEADER
            dgvFreelancers.ColumnHeadersDefaultCellStyle.BackColor =
                Color.DarkSlateBlue;

            dgvFreelancers.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvFreelancers.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Times New Roman",
                    14,
                    FontStyle.Bold
                );

            dgvFreelancers.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvFreelancers.ColumnHeadersHeight = 45;


            // ROWS
            dgvFreelancers.DefaultCellStyle.BackColor =
                Color.Lavender;

            dgvFreelancers.DefaultCellStyle.ForeColor =
                Color.DarkBlue;

            dgvFreelancers.DefaultCellStyle.Font =
                new Font(
                    "Times New Roman",
                    12,
                    FontStyle.Regular
                );

            dgvFreelancers.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            // SELECTED ROW
            dgvFreelancers.DefaultCellStyle.SelectionBackColor =
                Color.MediumPurple;

            dgvFreelancers.DefaultCellStyle.SelectionForeColor =
                Color.White;


            dgvFreelancers.RowTemplate.Height = 45;

            dgvFreelancers.GridColor =
                Color.MediumPurple;

            dgvFreelancers.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
        }
    }
}