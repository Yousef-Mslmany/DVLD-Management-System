using DVLD.Global_Calsses;
using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD.Licenses.Local_Licenses.Controls;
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

namespace DVLD.Applications.Releas_Detained_License
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {
        private int _SelectedLicenseID = -1;
        private decimal _ApplicationFees = 0;

        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
        }

        public frmReleaseDetainedLicenseApplication(int LicenseID) : this()
        {
            _SelectedLicenseID = LicenseID;
        }

        public void _ResetDetainLabels()
        {
            lblDetainID.Text = "[????]";
            lblDetainDate.Text = "[??/??/????]";
            lblFineFees.Text = "[$$$$]";
            lblTotalFees.Text = "[$$$$]";
            lblCreatedBy.Text = "[????]";
            lblApplicationID.Text = "[????]";
        }

        public void _ResetDefaultValues()
        {
            _SelectedLicenseID = -1;
            _ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).ApplicationFees;

            lblLicenseID.Text = "[????]";
            lblApplicationFees.Text = _ApplicationFees.ToString();
            _ResetDetainLabels();

            llShowLicensesInfo.Enabled = false;
            llShowLicensesHistory.Enabled = false;
            btnRelease.Enabled = false;
        }

        private void frmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            int initialLicenseID = _SelectedLicenseID;
            _ResetDefaultValues();

            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
            llShowLicensesHistory.Enabled = false;
            llShowLicensesInfo.Enabled = false;
            btnRelease.Enabled = false;

            if(initialLicenseID != -1)
            {
                ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(initialLicenseID);
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            }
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
            llShowLicensesHistory.Enabled = true;
            llShowLicensesInfo.Enabled = false;

            if (!clsDetainedLicense.IsDetainedLicenseExistByLicense(SelectedLicense.LicenseID) || SelectedLicense.DetainedInfo == null)
            {
                _ResetDetainLabels();
                MessageBox.Show("Selected license is not detained, please choose another one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRelease.Enabled = false;
                return;
            }


            lblDetainID.Text = SelectedLicense.DetainedInfo.DetainID.ToString();
            lblDetainDate.Text = SelectedLicense.DetainedInfo.DetainDate.ToShortDateString();
            lblCreatedBy.Text = SelectedLicense.DetainedInfo.CreatedByUserInfo.UserName;
            lblFineFees.Text = SelectedLicense.DetainedInfo.FineFees.ToString();
            lblTotalFees.Text = (_ApplicationFees + SelectedLicense.DetainedInfo.FineFees).ToString();          
            lblApplicationID.Text = "[????]";


            btnRelease.Enabled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null)
                return;

            if (MessageBox.Show("Are you sure you want to Release the license?", "Confirm Detain", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;
            bool isReleased = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(
                clsGlobal.CurrentUser.UserID, ref ApplicationID);

            if (!isReleased)
            {
                MessageBox.Show("Failed to release the detained license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationID.Text = ApplicationID.ToString();
            MessageBox.Show("Detained license released successfully.", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowLicensesInfo.Enabled = true;
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null) return;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lblLicenseID.Text == "[????]") return;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(Convert.ToInt32(lblLicenseID.Text));
            frm.ShowDialog();
        }
    }
}
