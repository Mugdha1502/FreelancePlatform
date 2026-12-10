using FreelancePlatform.Helpers;
using FreelancePlatform.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace FreelancePlatform.Forms
{
    public partial class ClientMyProfileForm : Form
    {
        private readonly int clientId;

        private readonly ClientService clientService =
            new ClientService();

        public ClientMyProfileForm(int clientId)
        {
            InitializeComponent();

            FormStyleHelper.ApplyStyle(this);

            this.clientId = clientId;

            btnSaveChanges.Click +=
                btnSaveChanges_Click;

            btnBack.Click +=
                btnBack_Click;

            LoadClientProfile();
        }

        // =====================================================
        // LOAD CLIENT PROFILE
        // =====================================================
        private void LoadClientProfile()
        {
            try
            {
                DataRow? profile =
                    clientService
                        .GetClientProfile(clientId);

                if (profile == null)
                {
                    MessageBox.Show(
                        "Client profile could not be found.",
                        "Profile Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    Close();
                    return;
                }

                txtFullName.Text =
                    profile["FullName"] == DBNull.Value
                        ? ""
                        : profile["FullName"].ToString();

                txtEmail.Text =
                    profile["Email"] == DBNull.Value
                        ? ""
                        : profile["Email"].ToString();

                txtPhoneNumber.Text =
                    profile["PhoneNumber"] == DBNull.Value
                        ? ""
                        : profile["PhoneNumber"].ToString();

                txtCompanyName.Text =
                    profile["CompanyName"] == DBNull.Value
                        ? ""
                        : profile["CompanyName"].ToString();

                txtAddrees.Text =
                    profile["Address"] == DBNull.Value
                        ? ""
                        : profile["Address"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your profile:\n" +
                    ex.Message,
                    "Profile Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================================
        // SAVE PROFILE
        // =====================================================
        private void btnSaveChanges_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                string companyName =
                    txtCompanyName.Text.Trim();

                string address =
                    txtAddrees.Text.Trim();

                if (string.IsNullOrWhiteSpace(companyName))
                {
                    MessageBox.Show(
                        "Please enter the company name.",
                        "Company Name Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtCompanyName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(address))
                {
                    MessageBox.Show(
                        "Please enter the address.",
                        "Address Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtAddrees.Focus();
                    return;
                }

                bool success =
                    clientService.UpdateClientProfile(
                        clientId,
                        companyName,
                        address
                    );

                if (success)
                {
                    MessageBox.Show(
                        "Profile updated successfully.",
                        "Profile Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadClientProfile();
                }
                else
                {
                    MessageBox.Show(
                        "No profile changes were saved.",
                        "Profile",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update your profile:\n" +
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
        // EXISTING DESIGNER EVENT
        // =====================================================
        private void textBox1_TextChanged(
            object? sender,
            EventArgs e)
        {
            // Kept because the Designer currently connects
            // txtAddrees.TextChanged to this event.
        }
    }
}