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
using static DVLD_Business.clsLicense;

namespace DVLD.Applications.Repleace_Lost_Or_Damaged_License
{
    public partial class frmReplaceLostOrDamagedLicense : Form
    {
        private int _NewLicenseID = -1;

        public frmReplaceLostOrDamagedLicense()
        {
            InitializeComponent();
        }

        private int _GetApplicationTypeID()
        {
            if(rbDamagedLicense.Checked)
                return (int)clsApplication.enApplicationType.ReplacementForADamagedDrivingLicense;
            else
                return (int)clsApplication.enApplicationType.ReplacementForALostDrivingLicense;

        }

        private clsLicense.enIssueReason _GetIssueReason()
        {
            if (rbDamagedLicense.Checked)
                return clsLicense.enIssueReason.ReplacementForDamaged;
            else
                return clsLicense.enIssueReason.ReplacementForLost;
        }

        private void _UpdateReplacementTypeUI()
        {
            if (rbDamagedLicense.Checked)
                lblTitle.Text = "Replacement for Damaged License";
            else
                lblTitle.Text = "Replacement for Lost License";

            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).ApplicationFees.ToString();
        }

        private void _ResetDefaultValues()
        {
            _NewLicenseID = -1;

            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            lblLRApplicationID.Text = "[????]";
            lblReplacedLicenseID.Text = "[????]";
            lblOldLicenseID.Text = "[????]";

            llShowLicensesHistory.Enabled = false;
            llShowNewLicensesInfo.Enabled = false;
            btnIssueReplacement.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int OldLicenseID)
        {
            clsLicense SelectedLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;

            if (OldLicenseID == -1 || SelectedLicense == null)
            {
                _ResetDefaultValues();
                return;
            }

            lblOldLicenseID.Text = OldLicenseID.ToString();
            lblReplacedLicenseID.Text = "[????]";
            lblLRApplicationID.Text = "[????]";
            llShowLicensesHistory.Enabled = true;
            llShowNewLicensesInfo.Enabled = false;

            if (!SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected license is not active, it might be already renewed or replaced. Please choose an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }

            if (clsDetainedLicense.IsDetainedLicenseExistByLicense(OldLicenseID))
            {
                MessageBox.Show("Selected license is currently detained! You must release it first before performing this action.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }

            btnIssueReplacement.Enabled = true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to replace the license?", "Confirm Replacement", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Replace
                (_GetIssueReason(), clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Failed to issue a replacement for this license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _NewLicenseID = NewLicense.LicenseID;
            lblLRApplicationID.Text = NewLicense.ApplicationID.ToString();
            lblReplacedLicenseID.Text = _NewLicenseID.ToString();

            MessageBox.Show("License Replaced Successfully with ID = " + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssueReplacement.Enabled = false;
            gbReplacementFor.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llShowNewLicensesInfo.Enabled = true;

        }

        private void llShowNewLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_NewLicenseID == -1) return;

            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null)
                return;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void frmReplaceLostOrDamagedLicense_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            rbDamagedLicense.Checked = true;
            _UpdateReplacementTypeUI();

            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDamagedLicense.Checked)
                _UpdateReplacementTypeUI();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLostLicense.Checked)
                _UpdateReplacementTypeUI();
        }
    }
}
