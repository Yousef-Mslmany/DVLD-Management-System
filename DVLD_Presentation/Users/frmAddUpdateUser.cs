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

namespace DVLD.User
{
    public partial class frmAddUpdateUser : Form
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        private int _UserID = -1;
        private clsUser _User;


        public frmAddUpdateUser()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;
            _Mode = enMode.Update;
        }

        private void _ResetDefaultValues()
        {
            if (_Mode == enMode.AddNew)
            {
                lblAddEditUser.Text = "Add New User";
                lblAddNewUser.Text = "Add New User";

                btnNext1.Enabled = false;
                btnSave.Enabled = false;
                tpLoginInfo.Enabled = false;
                _User = new clsUser();

                ctrlPersonCardWithFilter1.FilterEnabled = true;
                ctrlPersonCardWithFilter1.ResetPersonInfo();
                ctrlPersonCardWithFilter1.FilterFocus();
            }
            else
            {
                lblAddEditUser.Text = "Update User";
                lblAddNewUser.Text = "Update User";

                btnNext1.Enabled = true;
                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }

            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            cbIsActive.Checked = true;
        }

        private void _LoadData()
        {
            _User = clsUser.FindByUserID(_UserID);

            if (_User == null)
            {
                MessageBox.Show("This form will be closed because No User with ID = " + _UserID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlPersonCardWithFilter1.FilterEnabled = false;
            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);

            lblUserID.Text = _UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            cbIsActive.Checked = _User.IsActive;
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            txtConfirmPassword.PasswordChar = '*';
            txtPassword.PasswordChar = '*';

            ctrlPersonCardWithFilter1.OnPersonSelected += CtrlPersonCardWithFilter1_OnPersonSelected;

            if(_Mode == enMode.Update)
            _LoadData();
        }

        private void CtrlPersonCardWithFilter1_OnPersonSelected(int PersonID)
        {
            if (_Mode == enMode.AddNew)
            {
                _User.PersonID = PersonID;
                btnNext1.Enabled = (PersonID != -1);
                btnSave.Enabled = false;
                tpLoginInfo.Enabled = false;
            }
        }

        private void btnNext1_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                tpAddNewUser.SelectedIndex = 1;
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                return;
            }

            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please first choose a person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsUser.PersonIsUser(ctrlPersonCardWithFilter1.PersonID))
            {
                MessageBox.Show("Selected Person already has a user, choose another one.", "Select another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnNext1.Enabled = false;
            }
            else
            {
                tpLoginInfo.Enabled = true;
                tpAddNewUser.SelectedIndex = 1;
                btnSave.Enabled = true;
            }
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            string userNameInput = txtUserName.Text.Trim();

            if (string.IsNullOrWhiteSpace(userNameInput))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "UserName Cannot be blank");
            }
            else if (_User.UserName != userNameInput && clsUser.IsUserExist(userNameInput))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "UserName is used for another User!");
            }
            else
            {
                errorProvider1.SetError(txtUserName, null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Password cannot be blank!");
            }
            else
            {
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "This field must be filled in");
            }
            else if (txtConfirmPassword.Text.Trim() != txtPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Password Confirmation does not match Password!");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please complete the required fields correctly!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _User.UserName = txtUserName.Text.Trim();
            _User.Password = txtPassword.Text.Trim();
            _User.IsActive = cbIsActive.Checked;

            if (_User.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _UserID = _User.UserID;
                lblUserID.Text = _UserID.ToString();

                _Mode = enMode.Update;
                lblAddEditUser.Text = "Update User";
                lblAddNewUser.Text = "Update User";
                ctrlPersonCardWithFilter1.FilterEnabled = false;
            }
            else
            {
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}