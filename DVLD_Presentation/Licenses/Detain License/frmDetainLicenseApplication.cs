using DVLD.Global_Calsses;
using DVLD.Licenses.Local_Licenses;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsLicense;

namespace DVLD.Licenses.Detain_License
{
    public partial class frmDetainLicenseApplication : Form
    {
        private int _DetainID = -1;
        private int _SelectedLicenseID = -1;

        public frmDetainLicenseApplication()
        {
            InitializeComponent();
        }

        public void _ResetDefaultValues()
        {
            _DetainID = -1;
            _SelectedLicenseID = -1;

            lblDetainID.Text = "[????]";
            lblLicenseID.Text = "[????]";
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName.ToString();
            txtFineFees.Text = "";

            txtFineFees.Enabled = false;
            llShowLicensesHistory.Enabled = false;
            llShowLicensesInfo.Enabled = false;
            btnDetain.Enabled = false;
        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int OldLicenseID)
        {
            clsLicense SelectedLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;

            if (OldLicenseID == -1 || SelectedLicense == null)
            {
                _ResetDefaultValues();
                return;
            }

            _SelectedLicenseID = OldLicenseID;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            lblDetainID.Text = "[????]";
            llShowLicensesHistory.Enabled = true;
            llShowLicensesInfo.Enabled = false;

            if (!SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected license is not active, please choose an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnDetain.Enabled = false;
                txtFineFees.Enabled =false;
                return;
            }

            if (clsDetainedLicense.IsDetainedLicenseExistByLicense(SelectedLicense.LicenseID))
            {
                MessageBox.Show("Selected license is already detained, Please choose anther one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnDetain.Enabled = false;
                txtFineFees.Enabled = false;
                return;
            }

            txtFineFees.Enabled = true;
            txtFineFees.Focus();
            btnDetain.Enabled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null)
                return;

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! Put the mouse over the red icon(s) to see the error.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to Detain the license?", "Confirm Detain", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            _DetainID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(
                Convert.ToDecimal(txtFineFees.Text.Trim()), clsGlobal.CurrentUser.UserID);

            if (_DetainID == -1)
            {
                MessageBox.Show("Failed to detain license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainID.ToString();
            MessageBox.Show("License detained successfully with ID = " + _DetainID.ToString(), "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDetain.Enabled = false;
            txtFineFees.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicensesInfo.Enabled = true;
        }

        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_SelectedLicenseID == -1)
                return;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null)
                return;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Fees cannot be empty!");
            }
            else if (!decimal.TryParse(txtFineFees.Text, out decimal fees) || fees < 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Please enter a valid number!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFineFees, "");
            }
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
