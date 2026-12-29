using DVLD.Applications.Application_Types;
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

namespace DVLD.Applications
{
    public partial class frmListApplicationTypes : Form
    {
        private DataTable _dtAllApplicationTypes = new DataTable();

        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void _RefreshApplicationTypesList()
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvListApplicationTypes.DataSource = _dtAllApplicationTypes;
            lblNumberOfRecord.Text = dgvListApplicationTypes.RowCount.ToString();

            if (dgvListApplicationTypes.Rows.Count > 0)
            {
                dgvListApplicationTypes.Columns[0].HeaderText = "Application ID";
                dgvListApplicationTypes.Columns[0].Width = 150;

                dgvListApplicationTypes.Columns[1].HeaderText = "Application Title";
                dgvListApplicationTypes.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvListApplicationTypes.Columns[2].HeaderText = "Application Fees";
                dgvListApplicationTypes.Columns[2].Width = 150;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListApplicationType_Load(object sender, EventArgs e)
        {
            _RefreshApplicationTypesList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationTypes frm = new frmEditApplicationTypes((int)dgvListApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshApplicationTypesList();
        }

    }
}
