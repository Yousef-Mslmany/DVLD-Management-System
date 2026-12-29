using DVLD.Global_Calsses;
using DVLD.Licenses;
using DVLD.Licenses.International_Licenses;
using DVLD_Business;
using System;
using System.Windows.Forms;

namespace DVLD.Applications.International_License
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        private int _InternationalLicenseID = -1;
        private decimal _ApplicationFees = 0;

        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        private void _ResetDefaultValues()
        {
            _InternationalLicenseID = -1;
            _ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;

            lblILApplicationID.Text = "[????]";
            lblILLicenseID.Text = "[????]";
            lblLocalLicenseID.Text = "[????]";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lblIsuueDate.Text = lblApplicationDate.Text;
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString("dd/MMM/yyyy");
            lblFees.Text = _ApplicationFees.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;

            llShowLicensesHistory.Enabled = false;
            llShowLicensesInfo.Enabled = false;
            btnIssue.Enabled = false;
        }

        private clsInternationalDrivingLicenseApplication _PrepareInternationalLicenseData(clsLicense SelectedLicense)
        {
            clsInternationalDrivingLicenseApplication InternationalLicense = new clsInternationalDrivingLicenseApplication();

            InternationalLicense.ApplicantPersonID = SelectedLicense.DriverInfo.PersonID;
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            InternationalLicense.LastStatusDate = DateTime.Now;
            InternationalLicense.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            InternationalLicense.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            InternationalLicense.DriverID = SelectedLicense.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = SelectedLicense.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;

            return InternationalLicense;
        }

        private void _SaveInternationalLicense(clsInternationalDrivingLicenseApplication InternationalLicense)
        {
            if (InternationalLicense.Save())
            {
                _InternationalLicenseID = InternationalLicense.InternationalLicenseID;
                lblILApplicationID.Text = InternationalLicense.ApplicationID.ToString();
                lblILLicenseID.Text = InternationalLicense.InternationalLicenseID.ToString();


                MessageBox.Show("International License Issued Successfully with ID: " + InternationalLicense.InternationalLicenseID.ToString(),
                    "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);


                llShowLicensesInfo.Enabled = true;
                btnIssue.Enabled = false;
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            }
            else
            {
                MessageBox.Show("Failed to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int LocalLicenseID)
        {
            clsLicense SelectedLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;

            if (LocalLicenseID == -1 || SelectedLicense == null)
            {
                _ResetDefaultValues();
                return;
            }

            _InternationalLicenseID = -1;
            lblLocalLicenseID.Text = LocalLicenseID.ToString();
            lblILApplicationID.Text = "[????]";
            lblILLicenseID.Text = "[????]";
            llShowLicensesHistory.Enabled = true;
            llShowLicensesInfo.Enabled = false;

            if (SelectedLicense.LicensesClass != 3)
            {
                MessageBox.Show("International license can only be issued using an ordinary driving license (Class 3).", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            if (!SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected license is not active, please choose an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            if (clsDetainedLicense.IsDetainedLicenseExistByLicense(LocalLicenseID))
            {
                MessageBox.Show("Selected license is currently detained! You must release it first before performing this action.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            if (SelectedLicense.IsLicenseExpired())
            {
                MessageBox.Show("Selected license is expired! Please renew it first.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            int ActiveInternationalLicenseID = clsInternationalDrivingLicenseApplication.GetActiveInternationalLicenseIDByDriverID(SelectedLicense.DriverID);

            if (ActiveInternationalLicenseID != -1)
            {
                MessageBox.Show($"Person already has an active international license with ID = {ActiveInternationalLicenseID}.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _InternationalLicenseID = ActiveInternationalLicenseID;
                lblILLicenseID.Text = _InternationalLicenseID.ToString();
                llShowLicensesInfo.Enabled = true;
                btnIssue.Enabled = false;
                return;
            }
           
            btnIssue.Enabled = true;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLicense SelectedLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;

            if (SelectedLicense == null)
                return;

            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            

            clsInternationalDrivingLicenseApplication InternationalLicense = _PrepareInternationalLicenseData(SelectedLicense);
            _SaveInternationalLicense(InternationalLicense);
        }

        private void llShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo == null)
                return;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_InternationalLicenseID == -1)
                return;

            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_InternationalLicenseID);
            frm.ShowDialog();
        }
    }
}