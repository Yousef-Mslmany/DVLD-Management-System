using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DVLD.User
{
    public partial class frmListUsers : Form
    {
        private DataTable _dtAllUsers = new DataTable();

        public frmListUsers()
        {
            InitializeComponent();
        }

        private void _RefreshUsersList()
        {
            _dtAllUsers = clsUser.GetAllUsers();
            dgvlistUsers.DataSource = _dtAllUsers;
            cbFilter.SelectedIndex = 0;
            lblNumberOfRecord.Text = dgvlistUsers.RowCount.ToString();

            if (dgvlistUsers.Columns.Count > 0)
            {
                dgvlistUsers.Columns[0].HeaderText = "User ID";
                dgvlistUsers.Columns[0].Width = 160;

                dgvlistUsers.Columns[1].HeaderText = "Person ID";
                dgvlistUsers.Columns[1].Width = 160;

                dgvlistUsers.Columns[2].HeaderText = "Full Name";
                dgvlistUsers.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvlistUsers.Columns[3].HeaderText = "User Name";
                dgvlistUsers.Columns[3].Width = 160;

                dgvlistUsers.Columns[4].HeaderText = "Is Active";
                dgvlistUsers.Columns[4].Width = 160;
            }
        }
        
        private void frmListUsers_Load(object sender, EventArgs e)
        {
            txtSearchUser.Visible = false;
            cbIsActive.Visible = false;
            _RefreshUsersList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dtAllUsers.DefaultView.RowFilter = "";
            lblNumberOfRecord.Text = dgvlistUsers.Rows.Count.ToString();    
            txtSearchUser.Text = "";
            

            if (cbFilter.Text == "Is Active")
            {
                txtSearchUser.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0;
                cbIsActive.Focus();
            }
            else
            {
                cbIsActive.Visible = false;
                txtSearchUser.Visible = (cbFilter.Text != "None");

                if(txtSearchUser.Visible)
                    txtSearchUser.Focus();
            }
        }

        private void txtSearchUser_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "User ID":
                    FilterColumn = "UserID";
                    break;

                case "User Name":
                    FilterColumn = "UserName";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                default:
                    FilterColumn = "None";
                    break;


            }

            string filterValue = txtSearchUser.Text.Trim();

            if(filterValue == "" || FilterColumn == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblNumberOfRecord.Text = dgvlistUsers.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "UserID" || FilterColumn == "PersonID")
            {
                if (int.TryParse(filterValue, out int id))
                    _dtAllUsers.DefaultView.RowFilter = $"[{FilterColumn}] = {id}";
                else
                    _dtAllUsers.DefaultView.RowFilter = "1 = 0";
            }
            else
            {
                string safeValue = filterValue.Replace("'", "''");
                _dtAllUsers.DefaultView.RowFilter = $"[{FilterColumn}] LIKE '{safeValue}%'";
            }
            lblNumberOfRecord.Text = dgvlistUsers.Rows.Count.ToString(); 

        }

        private void txtSearchUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "PersonID" || cbFilter.Text == "UserID")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
            else if (cbFilter.Text == "FullName")
            {
                if (char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e) 
        {
            string ColumName = "IsActive";

            switch (cbIsActive.Text)
            {
                case "Yes":
                    _dtAllUsers.DefaultView.RowFilter = $" {ColumName} = {true} ";
                    break;

                case "No":
                    _dtAllUsers.DefaultView.RowFilter = $" {ColumName} = {false} ";
                    break;

                default:
                    _dtAllUsers.DefaultView.RowFilter = "";
                    break;
            }

            lblNumberOfRecord.Text = dgvlistUsers.Rows.Count.ToString();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            _RefreshUsersList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvlistUsers.CurrentRow == null)
                return;

            frmUserInfo frm = new frmUserInfo((int)dgvlistUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshUsersList();
        }

        private void editToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dgvlistUsers.CurrentRow == null)
                return;

            frmAddUpdateUser Frm1 = new frmAddUpdateUser((int)dgvlistUsers.CurrentRow.Cells[0].Value);
            Frm1.ShowDialog();
            _RefreshUsersList();
        }

        private void AddNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser Frm1 = new frmAddUpdateUser();
            Frm1.ShowDialog();
            _RefreshUsersList();
        }

        private void deleteToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dgvlistUsers.CurrentRow == null)
                return;

            if (MessageBox.Show("Are you sure you want to delete User [" + dgvlistUsers.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsUser.DeleteUser((int)dgvlistUsers.CurrentRow.Cells[0].Value))
                {

                    MessageBox.Show("User Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _RefreshUsersList();

                }

                else
                {
                    MessageBox.Show("User is not deleted due to data connected to it.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ChangePasswordtoolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dgvlistUsers.CurrentRow == null)
                return;

            frmChangeUserPassword frm = new frmChangeUserPassword((int)dgvlistUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature is NOT implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void phoneCallToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature is NOT implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

