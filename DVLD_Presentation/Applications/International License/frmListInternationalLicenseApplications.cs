using DVLD.Licenses;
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

namespace DVLD.Applications.International_License
{
    public partial class frmListInternationallicenseApplications : Form
    {
        private DataTable _dtInternationalLicenseApplications;

        public frmListInternationallicenseApplications()
        {
            InitializeComponent();
        }

        private void _FormatGridColumn()
        {
            if (dgvListILApplications.Rows.Count > 0)
            {
                dgvListILApplications.Columns[0].HeaderText = "Int.License ID";
                dgvListILApplications.Columns[0].Width = 160;

                dgvListILApplications.Columns[1].HeaderText = "Application ID";
                dgvListILApplications.Columns[1].Width = 150;

                dgvListILApplications.Columns[2].HeaderText = "Driver ID";
                dgvListILApplications.Columns[2].Width = 130;

                dgvListILApplications.Columns[3].HeaderText = "L.License ID";
                dgvListILApplications.Columns[3].Width = 130;

                dgvListILApplications.Columns[4].HeaderText = "Issue Date";
                dgvListILApplications.Columns[4].Width = 180;

                dgvListILApplications.Columns[5].HeaderText = "Expiration Date";
                dgvListILApplications.Columns[5].Width = 180;

                dgvListILApplications.Columns[6].HeaderText = "Is Active";
                dgvListILApplications.Columns[6].Width = 120;
            }
        }

        private void _UpdateRecordsCount()
        {
            lblNumberOfRecord.Text = dgvListILApplications.RowCount.ToString();
        }

        private void _RefreshILApplicationsList()
        {
            _dtInternationalLicenseApplications = clsInternationalDrivingLicenseApplication.GetAllInternationalDrivingLicenseApplications();
            dgvListILApplications.DataSource = _dtInternationalLicenseApplications;
            _FormatGridColumn();
            _UpdateRecordsCount();

        }

        private void _ApplyIntegerFilter(string IntData, string ColumName)
        {
            if (_dtInternationalLicenseApplications == null)
                return;

            if (string.IsNullOrEmpty(IntData))
            {
                _dtInternationalLicenseApplications.DefaultView.RowFilter = string.Empty;
            }
            else if(int.TryParse(IntData, out int ID))
            {
                _dtInternationalLicenseApplications.DefaultView.RowFilter = $"{ColumName} = {ID}";
            }
            else
                _dtInternationalLicenseApplications.DefaultView.RowFilter = "1 = 0";

            _UpdateRecordsCount();
        }

        private void frmListInternationallicenseApplications_Load(object sender, EventArgs e)
        {
            _RefreshILApplicationsList();

            cbFilter.SelectedIndex = 0;
            cbIsReleased.SelectedIndex = 0;
            txtSearchILApplication.Visible = false;
            cbIsReleased.Visible = false;
        }

        private void cbFilter_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (_dtInternationalLicenseApplications == null)
            {
                _dtInternationalLicenseApplications.DefaultView.RowFilter = string.Empty;
                _UpdateRecordsCount();
            }

            txtSearchILApplication.Text = string.Empty;

            if (cbFilter.Text == "None")
            {
                txtSearchILApplication.Visible = false;
                cbIsReleased.Visible = false;
            }
            else if (cbFilter.Text == "Is Active")
            {
                txtSearchILApplication.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.SelectedIndex = 0;
                cbIsReleased.Focus();
            }
            else
            {
                txtSearchILApplication.Visible = true;
                cbIsReleased.Visible = false;
                txtSearchILApplication.Focus();
            }
        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dtInternationalLicenseApplications == null)
                return;

            string filterColumn = "IsActive";

            switch (cbIsReleased.Text)
            {
                case "Yes":
                    _dtInternationalLicenseApplications.DefaultView.RowFilter = $"[{filterColumn}] = 1";
                    break;

                case "No":
                    _dtInternationalLicenseApplications.DefaultView.RowFilter = $"[{filterColumn}] = 0";
                    break;

                default:
                    _dtInternationalLicenseApplications.DefaultView.RowFilter = string.Empty;
                    break;
            }

            _UpdateRecordsCount();
        }

        private void txtSearchILApplication_TextChanged(object sender, EventArgs e)
        {
            string filterValue = txtSearchILApplication.Text.Trim();

            switch (cbFilter.Text)
            {
                case "International License ID":
                    _ApplyIntegerFilter(filterValue, "InternationalLicenseID");
                    break;

                case "Application ID":
                    _ApplyIntegerFilter(filterValue, "ApplicationID");
                    break;

                case "Driver ID":
                    _ApplyIntegerFilter(filterValue, "DriverID");
                    break;

                case "Local License ID":
                    _ApplyIntegerFilter(filterValue, "IssuedUsingLocalLicenseID");
                    break;

            }
        }

        private void txtSearchILApplication_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "International License ID" || cbFilter.Text == "Application ID" ||
                cbFilter.Text == "Driver ID" || cbFilter.Text == "Local License ID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void btnAddNewILApplication_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
            _RefreshILApplicationsList();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvListILApplications.CurrentRow == null)
                return;

            int DriverID = (int)dgvListILApplications.CurrentRow.Cells[2].Value;
            clsDriver Driver = clsDriver.Find(DriverID);

            if (Driver == null)
                return;

            frmPersonCardDetails frm = new frmPersonCardDetails(Driver.PersonID);
            frm.ShowDialog();
        }

        private void ShowLicenseDetailstoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dgvListILApplications.CurrentRow == null)
                return;

            int InternationalLicenseID = (int)dgvListILApplications.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();
        }

        private void ShowPersonLicenseHistorytoolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (dgvListILApplications.CurrentRow == null)
                return;

            int DriverID = (int)dgvListILApplications.CurrentRow.Cells[2].Value;
            clsDriver Driver = clsDriver.Find(DriverID);

            if (Driver == null)
                return;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(Driver.PersonID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
