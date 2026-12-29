using DVLD.Applications.Local_Driving_License.Controls;
using DVLD.Licenses;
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

namespace DVLD.Drivers
{
    public partial class frmListDrivers : Form
    {
        private DataTable _dtAllDriver;

        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void _RefreshTestAppointmentsList()
        {
            cbFilter.SelectedIndex = 0;
            txtSearchDriver.Visible = false;
            _dtAllDriver = clsDriver.GetAllDrivers();
            dgvListDrivers.DataSource = _dtAllDriver;
            lblNumberOfRecord.Text = dgvListDrivers.RowCount.ToString();

            if (dgvListDrivers.Rows.Count > 0)
            {
                dgvListDrivers.Columns[0].HeaderText = "Driver ID";
                dgvListDrivers.Columns[0].Width = 120;

                dgvListDrivers.Columns[1].HeaderText = "Person ID";
                dgvListDrivers.Columns[1].Width = 120;

                dgvListDrivers.Columns[2].HeaderText = "National No.";
                dgvListDrivers.Columns[2].Width = 140;

                dgvListDrivers.Columns[3].HeaderText = "Full Name";
                dgvListDrivers.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvListDrivers.Columns[4].HeaderText = "Date";
                dgvListDrivers.Columns[4].Width = 170;

                dgvListDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvListDrivers.Columns[5].Width = 150;
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            _RefreshTestAppointmentsList();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearchDriver.Visible = (cbFilter.Text != "None");

            if (cbFilter.Text == "None")
                txtSearchDriver.Enabled = false;
            else
                txtSearchDriver.Enabled = true;

            txtSearchDriver.Text = "";
            txtSearchDriver.Focus();
        }

        private void txtSearchDriver_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if(FilterColumn ==  "None" || txtSearchDriver.Text.Trim() == "")
            {
                _dtAllDriver.DefaultView.RowFilter = "";
                lblNumberOfRecord.Text = dgvListDrivers.Rows.Count.ToString();
                return;
            }

            if (FilterColumn != "FullName" && FilterColumn != "NationalNo")
                _dtAllDriver.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtSearchDriver.Text.Trim());
            else
                _dtAllDriver.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtSearchDriver.Text.Trim());

            lblNumberOfRecord.Text = dgvListDrivers.Rows.Count.ToString();
        }

        private void txtSearchDriver_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Person ID" || cbFilter.Text == "Driver ID")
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

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvListDrivers.CurrentRow.Cells["PersonID"].Value;
            frmPersonCardDetails frm = new frmPersonCardDetails(PersonID);
            frm.ShowDialog();
            _RefreshTestAppointmentsList();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvListDrivers.CurrentRow.Cells["PersonID"].Value;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }
    }
}
