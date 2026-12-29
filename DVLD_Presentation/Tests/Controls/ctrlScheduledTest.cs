using DVLD.Properties;
using DVLD_Business;
using System;
using System.Windows.Forms;

namespace DVLD.Test.Controls
{
    public partial class ctrlScheduledTest : UserControl
    {
        private int _TestAppointmentID = -1;
        private int _TestID = -1;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private clsLocalDrivingLicenseApplication _localDrivingLicenseApplication;
        private clsTestAppointment _TestAppointment;

        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;
                _UpdateTestTypeUI();
            }
        }


        public int TestAppointmentID
        { 
            get { return _TestAppointmentID; }
        } 
        public int TestID
        { 
            get { return _TestID; }
        }

        public ctrlScheduledTest()
        {
            InitializeComponent();
        }

        private void _UpdateTestTypeUI()
        {
            switch (_TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTestType.Image = Properties.Resources.Vision_512;
                    gbTestType.Text = "Vision Test";
                    break;

                case clsTestType.enTestType.WrittenTest:
                    pbTestType.Image = Properties.Resources.Written_Test_512;
                    gbTestType.Text = "Written Test";
                    break;

                default:
                    pbTestType.Image = Properties.Resources.driving_test_512;
                    gbTestType.Text = "Street Test";
                    break;
            }
        }

        private void _ResetScheduledTestInfo()
        {
            _TestAppointmentID = -1;
            _TestID = -1;

            lblDLAppID.Text = "[???]";
            lblDClass.Text = "[????]";
            lblName.Text = "[????]";
            lblTrial.Text = "[????]";
            lblDate.Text = "[??/??/????]";
            lblFees.Text = "[$$$]";
            lblTestID.Text = "Not Taken Yet";
        }

        private void _LoadBasicTestData()
        {
            int ldlAppID = _TestAppointment.LocalDrivingLicenseApplicationID;
            int totalTrials = clsTest.TotalTrials(ldlAppID, _TestTypeID);
            clsTest test = clsTest.FindByTestAppointmentID(_TestAppointmentID);

            lblDLAppID.Text = ldlAppID.ToString();
            lblDClass.Text = _localDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblName.Text = _localDrivingLicenseApplication.PersonFullName;
            lblTrial.Text = totalTrials.ToString();
            lblDate.Text = _TestAppointment.AppointmentDate.ToShortDateString();
            lblFees.Text = _TestAppointment.PaidFees.ToString();

            if (test != null)
            {
                _TestID = test.TestID;
                lblTestID.Text = _TestID.ToString();
            }
            else
            {
                _TestID = -1;
                lblTestID.Text = "Not Taken Yet";
            }
        }

        public void LoadInfo(int TestAppointmentID)
        {
            _TestAppointment = clsTestAppointment.Find(TestAppointmentID);

            if (_TestAppointment == null)
            {
                _ResetScheduledTestInfo();
                MessageBox.Show($"No Test Appointment with ID = {TestAppointmentID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_TestAppointment.LocalDrivingLicenseApplicationID);

            if (_localDrivingLicenseApplication == null)
            {
                _ResetScheduledTestInfo();
                MessageBox.Show($"No Local Driving License Application with ID = {_TestAppointment.LocalDrivingLicenseApplicationID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _TestAppointmentID = _TestAppointment.TestAppointmentID;
            this.TestTypeID = _TestAppointment.TestTypeID;

            _LoadBasicTestData();
        }
    }
}