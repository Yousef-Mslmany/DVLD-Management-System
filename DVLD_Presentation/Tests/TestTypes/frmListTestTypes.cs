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

namespace DVLD.Applications.Application_Test_Types
{
    public partial class frmListTestTypes : Form
    {
        private DataTable _dtAllTestTypes = new DataTable();

        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void _RefreshApplicationTestTypesList()
        {
            _dtAllTestTypes = clsTestType.GetAllTestTypes();
            dgvListTestTypes.DataSource = _dtAllTestTypes;
            lblNumberOfRecord.Text = dgvListTestTypes.RowCount.ToString();

            if (dgvListTestTypes.Rows.Count > 0)
            {

                dgvListTestTypes.Columns[0].HeaderText = "ID";
                dgvListTestTypes.Columns[0].Width = 120;

                dgvListTestTypes.Columns[1].HeaderText = "Title";
                dgvListTestTypes.Columns[1].Width = 200;

                dgvListTestTypes.Columns[2].HeaderText = "Description";
                dgvListTestTypes.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvListTestTypes.Columns[3].HeaderText = "Fees";
                dgvListTestTypes.Columns[3].Width = 100;
            }

        }

        private void frmListApplicationTestTypes_Load(object sender, EventArgs e)
        {
            _RefreshApplicationTestTypesList();
        }

        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestTypes frm = new frmEditTestTypes((clsTestType.enTestType)dgvListTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshApplicationTestTypesList();
        }
    }
}
