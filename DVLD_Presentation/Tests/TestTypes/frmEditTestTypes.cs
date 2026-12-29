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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD.Applications.Application_Test_Types
{
    public partial class frmEditTestTypes : Form
    {
        private clsTestType.enTestType _TestTypeID;
        private clsTestType _TestType;

        public frmEditTestTypes(clsTestType.enTestType TestTypeID)
        {
            _TestTypeID = TestTypeID;
            InitializeComponent();
        }

        private void _LoadData()
        {
            _TestType = clsTestType.Find(_TestTypeID);

            if (_TestType != null)
            {
                lblTestTypeID.Text = ((int)_TestTypeID).ToString();
                txtTestTypeTitle.Text = _TestType.TestTypeTitle.ToString();
                txtTestTypeDescription.Text = _TestType.TestTypeDescription;
                txtTestTypeFees.Text = _TestType.TestTypeFees.ToString();
            }
            else
            {
                MessageBox.Show("Could not find Test Type with id = " + _TestTypeID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private bool _SaveTestTypeData()
        {

            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not validate!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            _TestType.TestTypeTitle = txtTestTypeTitle.Text.Trim();
            _TestType.TestTypeDescription = txtTestTypeDescription.Text.Trim();
            _TestType.TestTypeFees = Convert.ToDecimal(txtTestTypeFees.Text);

            if (_TestType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            else
            {
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void frmEditApplicationTestTypes_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_SaveTestTypeData())
                this.Close();
        }

        private void txtTestTypeTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTestTypeTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTestTypeTitle, "Title cannot be empty!");
            }
            else
            {
                errorProvider1.SetError(txtTestTypeTitle, null);
            }
            
        }

        private void txtTestTypeDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTestTypeDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTestTypeDescription, "Description cannot be empty!");
            }
            else
            {
                errorProvider1.SetError(txtTestTypeDescription, null);
            }
        }

        private void txtTestTypeFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTestTypeFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTestTypeFees, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtTestTypeFees, null);

            }
            
            if(!clsValidation.IsNumber(txtTestTypeFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTestTypeFees, "Fees cannot be empty!");
            }
            else
            {
                errorProvider1.SetError(txtTestTypeFees, null);
            }

        }
    }
}
