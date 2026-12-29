using DVLD.Applications.Controls;
using DVLD.Global_Calsses;
using DVLD.Properties;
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

namespace DVLD.Test.Controls
{
    public partial class ctrlScheduleTest : UserControl
    {
        decimal _TotalFees = 0, _ApplicationFees = 0, _TestTypeFees = 0;
        int _LDLAppID = -1, _TotalTrial = 0, _RetakeAppID = -1, _TestAppointmentID = -1;
        clsTestType.enTestType _TestTypeID;
        clsLocalDrivingLicenseApplication _localDrivingLicenseApplication;
        clsTestAppointment _TestAppointment;

        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestType.Image = Resources.Vision_512;
                            break;
                        }
                    case clsTestType.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pbTestType.Image = Resources.Written_Test_512;
                            break;
                        }
                    case clsTestType.enTestType.PracticalStreetTest:
                        {
                            gbTestType.Text = "Street Test";
                            pbTestType.Image = Resources.driving_test_512;
                            break;
                        }
                }
            }
        }

        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

        private void _UpdateTestTypeUI()
        {
            if (_TestTypeID == clsTestType.enTestType.VisionTest)
            {
                pbTestType.Image = Properties.Resources.Vision_512;
                gbTestType.Text = "Vision Test";
            }
            else if (_TestTypeID == clsTestType.enTestType.WrittenTest)
            {
                pbTestType.Image = Properties.Resources.Written_Test_512;
                gbTestType.Text = "Written Test";
            }
            else
            {
                pbTestType.Image = Properties.Resources.driving_test_512;
                gbTestType.Text = "Street Test";
            }
        }

        private void _ResetScheduleTestInfo()
        {
            _LDLAppID = -1;
            _TestAppointmentID = -1;
            _RetakeAppID = -1;
            lblDLAppID.Text = "[????]";
            lblDClass.Text = "[????]";
            lblName.Text = "[????]";
            lblTrial.Text = "[????]";
            dtpTestDate.Value = DateTime.Now;
            lblFees.Text = "[????]";

            lblRAppFees.Text = "[????]";
            lblTotalFees.Text = "[????]";
            lblRTestAppID.Text = "N/A";
            btnSave.Enabled = false;
            dtpTestDate.Enabled = false;
        }

        private void _FillScheduleTestInfo(clsTestType.enTestType TestTypeID)
        {
            _LoadBasicTestData(TestTypeID);
            _HandleRetakeSection();
            _CalculateAndDisplayFees();
        }

        private void _LoadBasicTestData(clsTestType.enTestType TestTypeID)
        {
            _TotalTrial = clsTest.TotalTrials(_LDLAppID, TestTypeID);

            lblDLAppID.Text = _LDLAppID.ToString();
            lblDClass.Text = clsLicenseClass.Find(_localDrivingLicenseApplication.LicenseClassID).ClassName;
            lblName.Text = clsPerson.Find(_localDrivingLicenseApplication.ApplicantPersonID).FullName;
            lblTrial.Text = _TotalTrial.ToString();

            if(_TestAppointment.Mode == clsTestAppointment.enMode.AddNew)
            {
                dtpTestDate.MinDate = DateTime.Now;
                dtpTestDate.Value = DateTime.Now;
                _TestTypeFees = clsTestType.Find(TestTypeID).TestTypeFees;
            }
            else
            {
                if (_TestAppointment.AppointmentDate < DateTime.Now)
                    dtpTestDate.MinDate = _TestAppointment.AppointmentDate;
                else
                    dtpTestDate.MinDate = DateTime.Now;

                dtpTestDate.Value = _TestAppointment.AppointmentDate;
                _TestTypeFees = _TestAppointment.PaidFees;
            }

        }

        private bool _HandleAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked)
            {
                lblUserMessage.Text = "Person already sat for the test, appointment Locked";
                lblUserMessage.Visible = true;
                dtpTestDate.Enabled = false;
                btnSave.Enabled = false;
                return false;
            }

            lblUserMessage.Visible = false;
            dtpTestDate.Enabled = true;
            btnSave.Enabled = true;
            return true;
        }

        private bool _HandleActiveTestAppointmentConstraint()
        {
            if(_TestAppointment.Mode == clsTestAppointment.enMode.AddNew &&
                clsTestAppointment.IsThereAnActiveScheduledTest(_LDLAppID, _TestTypeID))
            {
                lblUserMessage.Text = "Person already has an active appointment for this test";
                lblUserMessage.Visible = true;
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;
                return false;
            }
            return true;
        }

        private bool _HandlePreviousTestConstraint()
        {
            switch (_TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:
                    lblUserMessage.Visible = false;

                    return true;

                case clsTestType.enTestType.WrittenTest:
                    if (!_localDrivingLicenseApplication.DosePassTestType(clsTestType.enTestType.VisionTest))
                    {
                        lblUserMessage.Text = "Cannot Schedule, Vision Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;
                    }


                    return true;

                case clsTestType.enTestType.PracticalStreetTest:

                    if (!_localDrivingLicenseApplication.DosePassTestType(clsTestType.enTestType.WrittenTest))
                    {
                        lblUserMessage.Text = "Cannot Schedule, Written Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;
                    }


                    return true;

            }
            return true;

        }

        private void _HandleRetakeSection()
        {
            if (_TestAppointment.Mode == clsTestAppointment.enMode.AddNew)
            {
                if (_TotalTrial > 0)
                {
                    gbRetakeTestInfo.Enabled = true;
                    lblScheduleTest.Text = "Schedule Retake Test";
                    _ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
                }
                else
                {
                    gbRetakeTestInfo.Enabled = false;
                    lblScheduleTest.Text = "Schedule Test";
                    _ApplicationFees = 0;
                }
                    _RetakeAppID = -1;
                    lblRTestAppID.Text = "N/A";
            }
            else
            {
                if(_TestAppointment.RetakeTestApplicationID != -1)
                {
                    gbRetakeTestInfo.Enabled = true;
                    lblScheduleTest.Text = "Schedule Retake Test";
                    _RetakeAppID = _TestAppointment.RetakeTestApplicationID;
                    lblRTestAppID.Text = _RetakeAppID.ToString();
                    _ApplicationFees = _TestAppointment.RetakeTestAppInfo?.PaidFees ?? 0;
                }
                else
                {
                    gbRetakeTestInfo.Enabled = false;
                    lblScheduleTest.Text = "Schedule Test";
                    _RetakeAppID = -1;
                    lblRTestAppID.Text = "N/A";
                    _ApplicationFees = 0;
                }
            }
        }

        private void _CalculateAndDisplayFees()
        {
            _TotalFees = _TestTypeFees + _ApplicationFees;

            lblFees.Text = _TestTypeFees.ToString();
            lblRAppFees.Text = _ApplicationFees.ToString();
            lblTotalFees.Text = _TotalFees.ToString();
        }

        public void LoadScheduleTestByLocalDrivingAppID(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID, int TestAppointmentID)
        {
            _LDLAppID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
            _TestAppointmentID = TestAppointmentID;
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            if (_localDrivingLicenseApplication == null)
            {
                _ResetScheduleTestInfo();

                MessageBox.Show("No Local Driving License Application with ID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_TestAppointmentID == -1)
                _TestAppointment = new clsTestAppointment();
            else
                _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_TestAppointment == null)
            {
                _ResetScheduleTestInfo();
                MessageBox.Show("Could not load Test Appointment data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _UpdateTestTypeUI();
            _FillScheduleTestInfo(_TestTypeID);

            if (!_HandleActiveTestAppointmentConstraint())
                return;

            if (!_HandleAppointmentLockedConstraint())
                return;

            if (!_HandlePreviousTestConstraint())
                return;

        }

        private bool _HandleRetakeApplicationCreation()
        {
            if (_TestAppointment.RetakeTestApplicationID != -1)
                return true;

            if (_TotalTrial <= 0 || _TestAppointment.Mode == clsTestAppointment.enMode.Update)
                return true;

            _RetakeAppID = clsApplication.AddNewApplication(
                    _localDrivingLicenseApplication.ApplicantPersonID,
                    DateTime.Now,
                    (int)clsApplication.enApplicationType.RetakeTest,
                    (byte)clsApplication.enApplicationStatus.Completed,
                    DateTime.Now,
                    _ApplicationFees,
                    clsGlobal.CurrentUser.UserID);

            if (_RetakeAppID == -1)
            {
                MessageBox.Show("Failed to create Retake Application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            _TestAppointment.RetakeTestApplicationID = _RetakeAppID;
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!_HandleRetakeApplicationCreation())
                return;

            if (_TestAppointment.Mode == clsTestAppointment.enMode.AddNew)
            {
                _TestAppointment.TestTypeID = _TestTypeID;
                _TestAppointment.LocalDrivingLicenseApplicationID = _LDLAppID;
                _TestAppointment.PaidFees = _TestTypeFees;
                _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            }
                _TestAppointment.AppointmentDate = dtpTestDate.Value;

            if (_TestAppointment.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblRTestAppID.Text = (_TestAppointment.RetakeTestApplicationID != -1)?
                    _TestAppointment.RetakeTestApplicationID.ToString() : "N/A";

                _TestAppointmentID = _TestAppointment.TestAppointmentID;
            }
            else
            {
                MessageBox.Show("Error: Data Is Not Saved.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
 
        }
    }
}
