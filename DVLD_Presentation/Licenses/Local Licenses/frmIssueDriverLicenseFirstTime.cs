using DVLD.Global_Calsses;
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

namespace DVLD.Licenses.Local_Licenses
{
    public partial class frmIssueDriverLicenseFirstTime : Form
    {
        private int _LDLApplicationID = -1;
        clsLocalDrivingLicenseApplication _LDLApplication;

        public frmIssueDriverLicenseFirstTime(int LDLApplicationID)
        {
            InitializeComponent();

            _LDLApplicationID = LDLApplicationID;
        }

        private void frmIssueDriverLicenseFirstTime_Load(object sender, EventArgs e)
        {
            txtNotes.Focus();
            _LDLApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_LDLApplicationID);

            if (_LDLApplication == null)
            {
                MessageBox.Show("No Application with ID = " + _LDLApplicationID.ToString(),
                                "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (!clsTest.PassedAllTests(_LDLApplication.LocalDrivingLicenseApplicationID))
            {
                MessageBox.Show("Person should pass all tests first.",
                                "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            int LicenseID = clsLicense.GetActiveLicenseIDByPersonID(_LDLApplication.ApplicantPersonID, _LDLApplication.LicenseClassID);
            if (LicenseID != -1)
            {
                MessageBox.Show("Person already has license before with License ID = " + LicenseID.ToString(),
                                "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDLApplicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            int LicenseID = _LDLApplication.IssueLicenseForTheFirstTime(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if (LicenseID != -1)
            {
                MessageBox.Show("License Issued Successfully with ID = " + LicenseID.ToString(),
                                "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Failed to Issue License.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
