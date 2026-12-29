using DVLD.Global_Calsses;
using DVLD.Licenses;
using DVLD.Licenses.International_Licenses;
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
using static DVLD_Business.clsApplication;

namespace DVLD.Applications.Renew_Local_License
{
    public partial class frmRenewLocalDrivingLicenseApplication : Form
    {
        private int _NewLicenseID = -1;
        private decimal _ApplicationFees = 0;

        public frmRenewLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValues()
        {
            _NewLicenseID = -1;
            _ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicenseService).ApplicationFees;


            lblRLApplicationID.Text = "[????]";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblIsuueDate.Text = lblApplicationDate.Text;
            lblExpirationDate.Text = "[??/??/????]";
            lblApplicationFees.Text = _ApplicationFees.ToString();
            lblLicenseFees.Text = "[$$$$]";
            lblTotalFees.Text = "[$$$$]";
            lblOldLicenseID.Text = "[????]";
            lblRenewedLicenseID.Text = "[????]";
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            txtNotes.Text = "";

            llShowLicensesHistory.Enabled = false;
            llShowNewLicensesInfo.Enabled = false;
            btnRenew.Enabled = false;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int LocalLicenseID)
        {
            clsLicense SelectedLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;

            if (LocalLicenseID == -1 || SelectedLicense == null)
            {
                _ResetDefaultValues();
                return;
            }

            int ValidityLength = SelectedLicense.LicenseClassInfo.DefaultValidityLength;
            decimal LicenseClassFees = SelectedLicense.LicenseClassInfo.ClassFees;

            lblOldLicenseID.Text = LocalLicenseID.ToString();
            lblExpirationDate.Text = DateTime.Now.AddYears(ValidityLength).ToString("dd/MMM/yyyy");
            lblLicenseFees.Text = LicenseClassFees.ToString();
            lblTotalFees.Text = (LicenseClassFees + _ApplicationFees).ToString();
            txtNotes.Text = SelectedLicense.Note;

            lblRenewedLicenseID.Text = "[????]";
            lblRLApplicationID.Text = "[????]";
            llShowLicensesHistory.Enabled = true;
            llShowNewLicensesInfo.Enabled = false;

            if (!SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected license is not active, it might be already renewed or replaced. Please choose an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            if (clsDetainedLicense.IsDetainedLicenseExistByLicense(LocalLicenseID))
            {
                MessageBox.Show("Selected license is currently detained! You must release it first before performing this action.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            if (!SelectedLicense.IsLicenseExpired())
            {
                MessageBox.Show("Selected license is not finish, please choose an finished license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            btnRenew.Enabled = true;
        }

        private void frmRenewLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.RenewLicense
                (txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Failed to Renew the License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _NewLicenseID = NewLicense.LicenseID;
            lblRLApplicationID.Text = NewLicense.ApplicationID.ToString();
            lblRenewedLicenseID.Text = _NewLicenseID.ToString();

            MessageBox.Show("License Renewed Successfully with ID = " + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenew.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowNewLicensesInfo.Enabled = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null) return;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverID);
            frm.ShowDialog();
        }

        private void llShowNewLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_NewLicenseID == -1) return;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

    }
}
