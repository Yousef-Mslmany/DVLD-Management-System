using DVLD.Licenses.International_Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD.Licenses.Local_Licenses.Controls;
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

namespace DVLD.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private int _DriverID = -1;
        private clsDriver _Driver;
        private DataTable _dtDriverLocalLicensesHistory = new DataTable();
        private DataTable _dtDriverInternationalLicensesHistory = new DataTable();

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        public void LoadLocalLicenseInfo()
        {
            _dtDriverLocalLicensesHistory = clsLicense.GetLocalLicenseHistory(_DriverID);
            dgvLocalLicenseHistory.DataSource = _dtDriverLocalLicensesHistory;
            lblNumberLocalLicenses.Text = dgvLocalLicenseHistory.Rows.Count.ToString();

            if (dgvLocalLicenseHistory.Rows.Count > 0)
            {
                dgvLocalLicenseHistory.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicenseHistory.Columns[0].Width = 110;

                dgvLocalLicenseHistory.Columns[1].HeaderText = "App.ID";
                dgvLocalLicenseHistory.Columns[1].Width = 110;

                dgvLocalLicenseHistory.Columns[2].HeaderText = "Class Name";
                dgvLocalLicenseHistory.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvLocalLicenseHistory.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicenseHistory.Columns[3].Width = 150;

                dgvLocalLicenseHistory.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicenseHistory.Columns[4].Width = 150;

                dgvLocalLicenseHistory.Columns[5].HeaderText = "Is Active";
                dgvLocalLicenseHistory.Columns[5].Width = 100;
            }
        }

        public void LoadInternationalLicenseHistory()
        {
            _dtDriverInternationalLicensesHistory = clsInternationalDrivingLicenseApplication.GetAllInternationalLicensesByDriverID(_DriverID);
            dgvInternationalLicenseHistory.DataSource = _dtDriverInternationalLicensesHistory;
            lblNumberInternationalLicenses.Text = dgvInternationalLicenseHistory.Rows.Count.ToString();

            if (dgvInternationalLicenseHistory.Rows.Count > 0)
            {
                dgvInternationalLicenseHistory.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenseHistory.Columns[0].Width = 130;

                dgvInternationalLicenseHistory.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenseHistory.Columns[1].Width = 120;

                dgvInternationalLicenseHistory.Columns[2].HeaderText = "L.License ID";
                dgvInternationalLicenseHistory.Columns[2].Width = 120;

                dgvInternationalLicenseHistory.Columns[3].HeaderText = "Issue Date";
                dgvInternationalLicenseHistory.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvInternationalLicenseHistory.Columns[4].HeaderText = "Expiration Date";
                dgvInternationalLicenseHistory.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvInternationalLicenseHistory.Columns[5].HeaderText = "Is Active";
                dgvInternationalLicenseHistory.Columns[5].Width = 100;
            }
        }

        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriver.Find(_DriverID);

            if (_Driver == null)
            {
                Clear();
                MessageBox.Show("There is no driver with ID = " + DriverID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadLocalLicenseInfo();
            LoadInternationalLicenseHistory();
        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindByPersonID(PersonID);
            if (_Driver == null)
            {
                Clear();
                MessageBox.Show("There is no driver linked with Person ID = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DriverID = _Driver.DriverID;
            LoadLocalLicenseInfo();
            LoadInternationalLicenseHistory();
        }

        public void Clear()
        {
            _DriverID = -1;
            _Driver = null;

            _dtDriverLocalLicensesHistory?.Clear();
            _dtDriverInternationalLicensesHistory?.Clear();

            dgvLocalLicenseHistory.DataSource = null;
            dgvInternationalLicenseHistory.DataSource = null;

            lblNumberLocalLicenses.Text = "0";
            lblNumberInternationalLicenses.Text = "0";
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLocalLicenseHistory == null)
                return;

            int LicenseID = (int)dgvLocalLicenseHistory.CurrentRow.Cells[0].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }

        private void InternationalLicenseHistoryToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dgvInternationalLicenseHistory == null)
                return;

            int InternationalLicenseID = (int)dgvInternationalLicenseHistory.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();
        }
    }
}
