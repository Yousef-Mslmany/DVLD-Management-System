using DVLD.Globale_Calsses;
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

namespace DVLD.Applications.Application_Types
{
    public partial class frmEditApplicationTypes : Form
    {
        private int _ApplicationID;
        private clsApplicationType _Application; 

        public frmEditApplicationTypes(int ApplicationID)
        {
            _ApplicationID = ApplicationID;
            InitializeComponent();
        }

        private void _LoadData()
        {
            _Application = clsApplicationType.Find(_ApplicationID);
            lblApplicationTypeID.Text = _ApplicationID.ToString();

            if (_Application != null)
            {
                txtApplicationTypeTitle.Text = _Application.ApplicationTypeTitle.ToString();
                txtApplicationTypeFees.Text = _Application.ApplicationFees.ToString();
            }
        }

        private void frmEditApplicationTypes_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not validate!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _Application.ApplicationTypeTitle = txtApplicationTypeTitle.Text.Trim();
            _Application.ApplicationFees = Convert.ToDecimal(txtApplicationTypeFees.Text);

            if (_Application.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtApplicationTypeTitle_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtApplicationTypeTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApplicationTypeTitle, "Title cannot be empty!");
            }
            else
            {
                errorProvider1.SetError(txtApplicationTypeTitle, null);
            }
        }

        private void txtApplicationTypeFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtApplicationTypeFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApplicationTypeFees, "Title cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtApplicationTypeFees, null);
            }

            if(!clsValidation.IsNumber(txtApplicationTypeFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApplicationTypeFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(txtApplicationTypeFees, null);
            }
        }
    }
}
