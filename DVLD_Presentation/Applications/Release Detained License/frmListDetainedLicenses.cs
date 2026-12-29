using DVLD.Licenses;
using DVLD.Licenses.Detain_License;
using DVLD.Licenses.International_Licenses;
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

namespace DVLD.Applications.Releas_Detained_License
{
    public partial class frmListDetainedLicenses : Form
    {
        private DataTable _dtAllDetainedLicenses;

        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }

        private void _FormatGridColumns()
        {
            if (dgvListDetainedLicenses.Rows.Count == 0 || dgvListDetainedLicenses.Columns.Count < 9)
                return;

            dgvListDetainedLicenses.Columns[0].HeaderText = "D.ID";
            dgvListDetainedLicenses.Columns[0].Width = 90;

            dgvListDetainedLicenses.Columns[1].HeaderText = "L.ID";
            dgvListDetainedLicenses.Columns[1].Width = 90;

            dgvListDetainedLicenses.Columns[2].HeaderText = "D.Date";
            dgvListDetainedLicenses.Columns[2].Width = 150;

            dgvListDetainedLicenses.Columns[3].HeaderText = "Is Released";
            dgvListDetainedLicenses.Columns[3].Width = 110;

            dgvListDetainedLicenses.Columns[4].HeaderText = "Fine Fees";
            dgvListDetainedLicenses.Columns[4].Width = 110;

            dgvListDetainedLicenses.Columns[5].HeaderText = "Release Date";
            dgvListDetainedLicenses.Columns[5].Width = 150;

            dgvListDetainedLicenses.Columns[6].HeaderText = "N.No.";
            dgvListDetainedLicenses.Columns[6].Width = 90;

            dgvListDetainedLicenses.Columns[7].HeaderText = "Full Name";
            dgvListDetainedLicenses.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvListDetainedLicenses.Columns[8].HeaderText = "Release App.ID";
            dgvListDetainedLicenses.Columns[8].Width = 140;
        }

        private void _UpdateRecordsCount()
        {
            lblNumberOfRecord.Text = dgvListDetainedLicenses.Rows.Count.ToString();
        }

        private void _RefreshDetainedLicenseApplicationsList()
        {
            _dtAllDetainedLicenses = clsDetainedLicense.GetAllDetainedLicenses();
            dgvListDetainedLicenses.DataSource = _dtAllDetainedLicenses;
            _FormatGridColumns();
            _UpdateRecordsCount();
        }

        private void _ApplyIntegerFilter(string IntData, string ColumName)
        {
            if (_dtAllDetainedLicenses == null)
                return;

            if (string.IsNullOrEmpty(IntData))
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Empty;
            }
            else if (int.TryParse(IntData, out int ID))
            {
                
                _dtAllDetainedLicenses.DefaultView.RowFilter = $"{ColumName} = {ID}";
            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = "1 = 0";
            }

                _UpdateRecordsCount();
        }

        private void _ApplyStringFilter(string StringData, string ColumName)
        {
            if (_dtAllDetainedLicenses == null)
                return;

            if (string.IsNullOrEmpty(StringData))

            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = $"{ColumName} LIKE '%{StringData}%'";
            }

            _UpdateRecordsCount();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListDetainedLicenses_Load(object sender, EventArgs e)
        {
            _RefreshDetainedLicenseApplicationsList();

            cbFilter.SelectedIndex = 0;
            cbIsReleased.SelectedIndex = 0;

            txtFilterValue.Visible = false;
            cbIsReleased.Visible = false;
        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dtAllDetainedLicenses == null)
                return;

            string ColumName = "[IsReleased]";

            switch (cbIsReleased.SelectedIndex)
            {
                case 1:
                    _dtAllDetainedLicenses.DefaultView.RowFilter = $"{ColumName} = 1";
                    break;

                case 2:
                    _dtAllDetainedLicenses.DefaultView.RowFilter = $"{ColumName} = 0";
                    break;

                default:
                    _dtAllDetainedLicenses.DefaultView.RowFilter = string.Empty;
                    break;
            }

            _UpdateRecordsCount();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(_dtAllDetainedLicenses != null)
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Empty;
                _UpdateRecordsCount();
            }

            txtFilterValue.Text = string.Empty;

            if (cbFilter.Text == "None")
            {
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = false;
            }
            else if (cbFilter.Text == "Is Released")
            {
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.SelectedIndex = 0;
                cbIsReleased.Focus();
            }
            else
            {
                txtFilterValue.Visible = true;
                cbIsReleased.Visible = false;
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string filterValue = txtFilterValue.Text.Trim();

            switch (cbFilter.Text)
            {
                case "Detain ID":
                    _ApplyIntegerFilter(filterValue, "[DetainID]");
                    break;

                case "National No.":
                    _ApplyStringFilter(filterValue, "[NationalNo]");
                    break;

                case "Full Name":
                    _ApplyStringFilter(filterValue, "[FullName]");
                    break;

                case "Release Application ID":
                    _ApplyIntegerFilter(filterValue, "[ReleaseApplicationID]");
                    break;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Detain ID" || cbFilter.Text == "Release Application ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
            else if (cbFilter.Text == "Full Name")
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
            _RefreshDetainedLicenseApplicationsList();
        }

        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
            _RefreshDetainedLicenseApplicationsList();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListDetainedLicenses.CurrentRow == null)
                return;

            int LicenseID = (int)dgvListDetainedLicenses.CurrentRow.Cells[1].Value;
            clsLicense license = clsLicense.Find(LicenseID);

            if (license == null)
                return; 

            frmPersonCardDetails frm = new frmPersonCardDetails(license.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void ShowLicenseDetailstoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dgvListDetainedLicenses.CurrentRow == null)
                return;

            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvListDetainedLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void ShowPersonLicenseHistorytoolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (dgvListDetainedLicenses.CurrentRow == null)
                return;

            int licenseID = (int)dgvListDetainedLicenses.CurrentRow.Cells[1].Value;
            clsLicense license = clsLicense.Find(licenseID);

            if (license == null)
                return;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(license.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void ReleaseDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListDetainedLicenses.CurrentRow == null)
                return;

            int licenseID = (int)dgvListDetainedLicenses.CurrentRow.Cells[1].Value;
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication(licenseID);
            frm.ShowDialog();
            _RefreshDetainedLicenseApplicationsList();
        }

        private void cmsEditOnApplication_Opening(object sender, CancelEventArgs e)
        {
            if (dgvListDetainedLicenses.SelectedRows.Count == 0 || dgvListDetainedLicenses.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            bool IsReleased = (bool)dgvListDetainedLicenses.CurrentRow.Cells[3].Value;

            ReleaseDetainedLicensesToolStripMenuItem.Enabled = !IsReleased;
        }

    }
}
