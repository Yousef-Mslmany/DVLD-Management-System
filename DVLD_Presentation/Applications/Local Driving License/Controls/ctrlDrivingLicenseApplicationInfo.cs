using DVLD.Global_Calsses;
using DVLD.Licenses.Local_Licenses;
using DVLD.People;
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

namespace DVLD.Applications.Local_Driving_License.Controls
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        private int _LDLAppID = -1, _LicenseID = -1;
        private clsLocalDrivingLicenseApplication _localDrivingLicenseApplication;

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfoByLocalDrivingAppID(int LocalDrivingLicenseApplicationID)
        {

            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);
            if (_localDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();


                MessageBox.Show("No Application with ApplicationID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LDLAppID = LocalDrivingLicenseApplicationID;

            _FillLocalDrivingLicenseApplicationInfo();
        }

        public void LoadApplicationInfoByApplicationID(int ApplicationID)
        {
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);
            if (_localDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();


                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LDLAppID = _localDrivingLicenseApplication.LocalDrivingLicenseApplicationID;

            _FillLocalDrivingLicenseApplicationInfo();
        }

        private void _FillLocalDrivingLicenseApplicationInfo()
        {
            _LDLAppID = _localDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _LicenseID = _localDrivingLicenseApplication.GetActiveLicenseID();

            llShowLicenseInfo.Enabled = (_LicenseID != -1);

            lblDLAppID.Text = _LDLAppID.ToString();

            lblAppliedForLicense.Text = clsLicenseClass.Find(_localDrivingLicenseApplication.LicenseClassID).ClassName;

            lblPassedTests.Text = _localDrivingLicenseApplication.GetPassedTestCount().ToString() + "/3";
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_localDrivingLicenseApplication.ApplicationID);
        }

        private void _ResetLocalDrivingLicenseApplicationInfo()
        {
            _LDLAppID = -1;
            _LicenseID = -1;
            lblAppliedForLicense.Text = "[????]";
            lblDLAppID.Text = "[????]";
            ctrlApplicationBasicInfo1.ResetApplicationInfo();
            lblPassedTests.Text = "[????]";
            llShowLicenseInfo.Enabled = false;
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_LicenseID == -1) return;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }
    }
}
