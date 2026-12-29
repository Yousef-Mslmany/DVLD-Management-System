using DVLD.Properties;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Licenses.International_Licenses.Controls
{
    public partial class ctrlDriverInternationalLicenseInfo : UserControl
    {
        private int _IDLAppID = -1;
        private clsInternationalDrivingLicenseApplication _IDLApp;

        public ctrlDriverInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        public int InternationalLicenseID
        {
            get { return _IDLAppID; }
        }

        private void _LoadPersonImage()
        {
            if(_IDLApp.DriverInfo.PersonInfo.Gender == 0)
                pbPerson.Image = Resources.Male_512;
            else
                pbPerson.Image = Resources.Female_512;

            string ImagePath = _IDLApp.DriverInfo.PersonInfo.ImagePath;

            if(ImagePath != "")
                if(File.Exists(ImagePath))
                    pbPerson.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        public void _ResetInternationalLicenseInfo()
        {
            _IDLAppID = -1;
            _IDLApp = null;

            lblName.Text = "[????]";
            lblIntLicenseID.Text = "[????]";
            lblLicenseID.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblGender.Text = "[????]";
            lblIssueDate.Text = "[??/??/????]";

            lblApplicationID.Text = "[????]";
            lblIsActive.Text = "[????]";
            lblDateOfBirth.Text = "[??/??/????]";
            lblDriverID.Text = "[????]";
            lblExpirationDate.Text = "[??/??/????]";
        }

        public void _FillInternationalLicenseInfo()
        {
            lblIntLicenseID.Text = _IDLAppID.ToString();
            lblApplicationID.Text = _IDLApp.ApplicationID.ToString();
            lblIsActive.Text = (_IDLApp.IsActive) ? "Yes" : "No";
            lblLicenseID.Text = _IDLApp.IssuedUsingLocalLicenseID.ToString();
            lblName.Text = _IDLApp.DriverInfo.PersonInfo.FullName;
            lblNationalNo.Text = _IDLApp.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = _IDLApp.DriverInfo.PersonInfo.Gender.ToString();
            lblDateOfBirth.Text = _IDLApp.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
            lblIssueDate.Text = _IDLApp.IssueDate.ToShortDateString();

            lblDriverID.Text = _IDLApp.DriverID.ToString();
            lblExpirationDate.Text = _IDLApp.ExpirationDate.ToShortDateString();

            _LoadPersonImage();
        }

        public void LoadInternationalLicenseInfoByLicenseID(int InternationalLicenseID)
        {
            _IDLAppID = InternationalLicenseID;
            _IDLApp = clsInternationalDrivingLicenseApplication.Find(_IDLAppID);

            if (_IDLApp == null)
            {
                _ResetInternationalLicenseInfo();

                MessageBox.Show("No License with International License ID = " + _IDLAppID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillInternationalLicenseInfo();
        }

    }
}
