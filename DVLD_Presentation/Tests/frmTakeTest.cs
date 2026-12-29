using DVLD.Global_Calsses;
using DVLD_Business;
using System;
using System.Windows.Forms;

namespace DVLD.Test
{
    public partial class frmTakeTest : Form
    {
        private int _TestAppointmentID = -1;
        private clsTest _Test;

        public frmTakeTest(int TestAppointmentID)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
        }

        private void _LoadTestResultUI()
        {
            if (ctrlScheduledTest1.TestAppointmentID == -1)
            {
                btnSave.Enabled = false;
                panelResult.Enabled = false;
                txtNotes.Enabled = false;
                lblUserMessage.Visible = false;
                return;
            }

            if (ctrlScheduledTest1.TestID != -1)
            {
                _Test = clsTest.Find(ctrlScheduledTest1.TestID);

                if (_Test != null)
                {
                    rbPass.Checked = _Test.TestResult;
                    rbFail.Checked = !_Test.TestResult;
                    txtNotes.Text = _Test.Notes;

                    lblUserMessage.Visible = true;
                    panelResult.Enabled = false;
                    txtNotes.Enabled = true;
                    btnSave.Enabled = true;
                }
            }
            else
            {
                _Test = new clsTest();

                rbPass.Checked = true;
                lblUserMessage.Visible = false;
                panelResult.Enabled = true;
                txtNotes.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.LoadInfo(_TestAppointmentID);
            _LoadTestResultUI();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Test.Mode == clsTest.enMode.AddNew)
            {
                if (MessageBox.Show("Are you sure you want to save? After that you cannot change the Pass/Fail results after you save.",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }
                _Test.TestAppointmentID = _TestAppointmentID;
                _Test.TestResult = rbPass.Checked;
                _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            }
            
            _Test.Notes = txtNotes.Text.Trim();

            if (_Test.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Data Is Not Saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}