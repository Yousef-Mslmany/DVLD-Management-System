using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsTestType;

namespace DVLD.Test
{
    public partial class frmListTestAppointments : Form
    {
        private DataTable _dtLicenseTestAppointments;

        private int _LDLApplicationID = -1;
        clsTestType.enTestType _TestType;

        public frmListTestAppointments(int LDLApplicationID, clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();

            _LDLApplicationID = LDLApplicationID;
            _TestType = TestTypeID;
        }

        private void _UpdateTestTypeUI()
        {
            switch(_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTestType.Image = Properties.Resources.Vision_512;
                    lblTitle.Text = "Vision Test Appointments";
                    this.Text = "Vision Test Appointments";
                    break;

                case clsTestType.enTestType.WrittenTest:
                    pbTestType.Image = Properties.Resources.Written_Test_512;
                    lblTitle.Text = "Written Test Appointments";
                    this.Text = "Written Test Appointments";
                    break;

                case clsTestType.enTestType.PracticalStreetTest:
                    pbTestType.Image = Properties.Resources.driving_test_512;
                    lblTitle.Text = "Street Test Appointments";
                    this.Text = "Street Test Appointments";
                    break;
            }
        }

        private void _RefreshTestAppointmentsList()
        {
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDLApplicationID);
            _dtLicenseTestAppointments = clsTestAppointment.GetTestAppointmentsPerTestType(_LDLApplicationID, _TestType);

            dgvListAppointments.DataSource = _dtLicenseTestAppointments;
            lblNumberOfRecord.Text = dgvListAppointments.RowCount.ToString();


            if (dgvListAppointments.Rows.Count > 0)
            {
                dgvListAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvListAppointments.Columns[0].Width = 150;

                dgvListAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvListAppointments.Columns[1].Width = 200;

                dgvListAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvListAppointments.Columns[2].Width = 150;

                dgvListAppointments.Columns[3].HeaderText = "Is Locked";
                dgvListAppointments.Columns[3].Width = 100;
            }
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _UpdateTestTypeUI();
            _RefreshTestAppointmentsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListAppointments.CurrentRow == null)
                return;

            frmScheduleTest frm = new frmScheduleTest(_LDLApplicationID, _TestType, (int)dgvListAppointments.CurrentRow.Cells["TestAppointmentID"].Value);
            frm.ShowDialog();
            _RefreshTestAppointmentsList();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListAppointments.CurrentRow == null)
                return;

            int TestAppointment = Convert.ToInt32(dgvListAppointments.CurrentRow.Cells["TestAppointmentID"].Value);

            frmTakeTest frm = new frmTakeTest(TestAppointment);
            frm.ShowDialog();
            _RefreshTestAppointmentsList();
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            if(clsTest.DoesPassTestType(_LDLApplicationID, _TestType))
            {
                MessageBox.Show("This person already Passed this Test before, you can only retake failed test.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(!clsTestAppointment.IsThereAnActiveScheduledTest(_LDLApplicationID, _TestType))
            {
                frmScheduleTest frm = new frmScheduleTest(_LDLApplicationID, _TestType, -1);
                frm.ShowDialog();
                _RefreshTestAppointmentsList();
            }
            else
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment .", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            e.Cancel = (dgvListAppointments.Rows.Count == 0 || dgvListAppointments.CurrentRow == null);
        }
    }
}
