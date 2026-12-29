using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD.Test;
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

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmListLocalDrivingLicenseApplication : Form
    {
        private DataTable _dtAllLocalDrivingLicenseApplications = new DataTable();

        public frmListLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void _RefreshLDLApplicationsList()
        {
            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvListLDLApplications.DataSource = _dtAllLocalDrivingLicenseApplications;

            if (dgvListLDLApplications.Rows.Count > 0)
            {

                dgvListLDLApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvListLDLApplications.Columns[0].Width = 120;

                dgvListLDLApplications.Columns[1].HeaderText = "Driving Class";
                dgvListLDLApplications.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvListLDLApplications.Columns[2].HeaderText = "National No.";
                dgvListLDLApplications.Columns[2].Width = 150;

                dgvListLDLApplications.Columns[3].HeaderText = "Full Name";
                dgvListLDLApplications.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvListLDLApplications.Columns[4].HeaderText = "Application Date";
                dgvListLDLApplications.Columns[4].Width = 170;

                dgvListLDLApplications.Columns[5].HeaderText = "Passed Tests";
                dgvListLDLApplications.Columns[5].Width = 150;
            }

            lblNumberOfRecord.Text = dgvListLDLApplications.RowCount.ToString();
            cbFilter.SelectedIndex = 0;
        }

        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            txtSearchLDLApplication.Visible = false;
            _RefreshLDLApplicationsList();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "None")            
                txtSearchLDLApplication.Visible = false;
            else
                txtSearchLDLApplication.Visible = true;

            if(txtSearchLDLApplication.Visible)
            {
                txtSearchLDLApplication.Text = "";
                txtSearchLDLApplication.Focus();
            }

            _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
            lblNumberOfRecord.Text = dgvListLDLApplications.Rows.Count.ToString();
        }

        private void txtSearchLDLApplication_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilter.Text)
            {
                case "L.D.LAppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "FullName":
                    FilterColumn = "FullName";
                    break;

                case "Status":
                    FilterColumn = "Status";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if(txtSearchLDLApplication.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                lblNumberOfRecord.Text = dgvListLDLApplications.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID")
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtSearchLDLApplication.Text.Trim());
            else
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtSearchLDLApplication.Text.Trim());

            lblNumberOfRecord.Text = dgvListLDLApplications.Rows.Count.ToString();

        }

        private void txtSearchLDLApplication_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "L.D.LAppID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
            else if (cbFilter.Text == "Full Name" || cbFilter.Text == "Status")
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void btnAddNewLDLApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
            _RefreshLDLApplicationsList();
        }

        private void showApplicationDetialsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frm =
                        new frmLocalDrivingLicenseApplicationInfo((int)dgvListLDLApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshLDLApplicationsList();
        }

        private void CancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                return;

            int localDrivingLicenseApplicationID = (int)dgvListLDLApplications.CurrentRow.Cells[0].Value;

            
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication 
                = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(localDrivingLicenseApplicationID);

            if (localDrivingLicenseApplication != null)
            {
                if (localDrivingLicenseApplication.SetCancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshLDLApplicationsList();
                }
                else
                {
                    MessageBox.Show("Could not cancel application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
        }

        private void DeleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete Application [" + dgvListLDLApplications.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                if (clsLocalDrivingLicenseApplication.Delete((int)dgvListLDLApplications.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Application Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshLDLApplicationsList();
                }
                else
                {
                    MessageBox.Show("Application was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmsEditOnApplication_Opening(object sender, CancelEventArgs e)
        {
            if (dgvListLDLApplications.SelectedRows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            int passedTests = Convert.ToInt32(dgvListLDLApplications.SelectedRows[0].Cells["PassedTestCount"].Value);
            int nextTest = passedTests + 1;
            string status = dgvListLDLApplications.SelectedRows[0].Cells["Status"].Value.ToString().Trim();

            bool isNew = (status == "New");
            bool isCompleted = (status == "Completed");

            scheduleViToolStripMenuItem.Enabled = (isNew && nextTest == (int)clsTestType.enTestType.VisionTest);
            scheduleWrittenTestToolStripMenuItem.Enabled = (isNew && nextTest == (int)clsTestType.enTestType.WrittenTest);
            scheduleStreetTestToolStripMenuItem.Enabled = (isNew && nextTest == (int)clsTestType.enTestType.PracticalStreetTest);

            SechduleTestsToolStripMenuItem.Enabled = (isNew && passedTests < (int)clsTestType.enTestType.PracticalStreetTest);

            EditApplicationToolStripMenuItem.Enabled = isNew;
            DeleteApplicationToolStripMenuItem.Enabled = isNew;
            CancelApplicationToolStripMenuItem.Enabled = isNew;

            IssueDrivingLicenseToolStripMenuItem.Enabled = (isNew && passedTests == (int)clsTestType.enTestType.PracticalStreetTest);

            ShowLicensetoolStripMenuItem1.Enabled = isCompleted;
        }

        private void dgvListLDLApplications_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvListLDLApplications.ClearSelection();
                dgvListLDLApplications.Rows[e.RowIndex].Selected = true;

                dgvListLDLApplications.CurrentCell = dgvListLDLApplications.Rows[e.RowIndex].Cells[e.ColumnIndex];
            }
        }
        
        private void scheduleViToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvListLDLApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.VisionTest);
            frm.ShowDialog();
            _RefreshLDLApplicationsList();
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvListLDLApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.WrittenTest);
            frm.ShowDialog();
            _RefreshLDLApplicationsList();
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvListLDLApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.PracticalStreetTest);
            frm.ShowDialog();
            _RefreshLDLApplicationsList();
        }

        private void IssueDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDriverLicenseFirstTime frm = new frmIssueDriverLicenseFirstTime((int)dgvListLDLApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshLDLApplicationsList();
        }

        private void ShowLicensetoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLDLApplications.CurrentRow.Cells[0].Value;

            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(
                LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
                _RefreshLDLApplicationsList();
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void ShowPersonLicenseHistorytoolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int LDLAppID = (int)dgvListLDLApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(LDLAppID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localDrivingLicenseApplication.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void EditApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLDLApplications.CurrentRow.Cells[0].Value;

            frmAddUpdateLocalDrivingLicenseApplication frm =
                         new frmAddUpdateLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            _RefreshLDLApplicationsList();
        }

    }
}
