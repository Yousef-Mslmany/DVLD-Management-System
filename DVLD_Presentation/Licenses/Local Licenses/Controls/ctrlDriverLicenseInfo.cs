    using DVLD.Applications.Controls;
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

    namespace DVLD.Licenses.Local_Licenses.Controls
    {
        public partial class ctrlDriverLicenseInfo : UserControl
        {
            private int _LicenseID = -1;
            private clsLicense _License;

            public clsLicense SelectedLicenseInfo
            {
                get { return _License; }
            }

            public int licenseID
            {
                get { return _LicenseID; }
            }

        public ctrlDriverLicenseInfo()
            {
                InitializeComponent();
            }

            private void _ResetLicenseInfo()
            {
                _LicenseID = -1;
                _License = null;
                pbPerson.Image = Resources.Male_512;

                lblClass.Text = "[????]";
                lblName.Text = "[????]";
                lblLicenseID.Text = "[????]";
                lblNationalNo.Text = "[????]";
                lblGender.Text = "[????]";
                lblIssueDate.Text = "[????]";
                lblIssueReason.Text = "[????]";
                lblNotes.Text = "[????]";

                lblIsActive.Text = "[????]";
                lblDateOfBirth.Text = "[????]";
                lblDriverID.Text = "[????]";
                lblExpirationDate.Text = "[????]";
                lblIsDetained.Text = "[????]";
            }

            private void _LoadPersonImage()
            {
                if(_License.DriverInfo.PersonInfo.Gender == 0)
                    pbPerson.Image = Resources.Male_512;
                else
                    pbPerson.Image = Resources.Female_512;
            
                string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

                if(!string.IsNullOrEmpty(ImagePath))
                {
                    if(File.Exists(ImagePath))
                        pbGender.ImageLocation = ImagePath;
                    else
                        MessageBox.Show("Could not find this image: " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void _FillLicenseInfo()
            {
                lblClass.Text = _License.LicenseClassInfo.ClassName;
                lblName.Text = _License.DriverInfo.PersonInfo.FullName;
                lblLicenseID.Text = _License.LicenseID.ToString();
                lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
                lblGender.Text = (_License.DriverInfo.PersonInfo.Gender == 0) ? "Male" : "Female";
                lblIssueDate.Text = _License.IssueDate.ToString("dd/MMM/yyyy");
                lblIssueReason.Text = _License.IssueReasonText;

                string Notes = _License.Note;
                lblNotes.Text = string.IsNullOrEmpty(Notes) ? "No Notes" : _License.Note;

                lblIsActive.Text = (_License.IsActive) ? "Yes" : "No";


                lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString("dd/MMM/yyyy");
                lblDriverID.Text = _License.DriverID.ToString();
                lblExpirationDate.Text = _License.ExpirationDate.ToString("dd/MMM/yyyy");

                if (clsDetainedLicense.IsDetainedLicenseExistByLicense(_License.LicenseID))
                    lblIsDetained.Text = "Yes";
                else
                    lblIsDetained.Text = "No";

                _LoadPersonImage();
            }
        
            public void LoadInfo(int LicenseID)
            {
                _LicenseID = LicenseID;
                _License = clsLicense.Find(LicenseID);

                if (_License == null)
                {
                    MessageBox.Show("No License with LicenseID = " + _LicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _ResetLicenseInfo();
                    return;
                }

                _FillLicenseInfo();
            }

        }
    }
