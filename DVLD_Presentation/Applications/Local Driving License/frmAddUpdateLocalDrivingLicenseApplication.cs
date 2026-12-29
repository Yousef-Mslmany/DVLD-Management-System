using DVLD.Global_Calsses;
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

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        private int _LDLApplicationID = -1;
        private clsLocalDrivingLicenseApplication _LDLApplication;

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;

        }

        public frmAddUpdateLocalDrivingLicenseApplication(int LDLApplicationID)
        {
            InitializeComponent();

            _LDLApplicationID = LDLApplicationID;
            if (_LDLApplicationID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

        }

        private void _FillLicenseClassesInComboBox()
        {
            cbLicenseClass.Items.Clear();
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }

        private void _ResetDefaultValues()
        {
            _FillLicenseClassesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblAddEditLocalDLApplication.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                lblDLApplicationID.Text = "[???]";

                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                btnSave.Enabled = false;
                _LDLApplication = new clsLocalDrivingLicenseApplication();

                
                ctrlPersonCardWithFilter1.FilterFocus();

                tpApplicationInfo.Enabled = false;

                int defaultIndex = cbLicenseClass.FindString("Class 3 - Ordinary driving license");
                cbLicenseClass.SelectedIndex = (defaultIndex != -1) ? defaultIndex : 0;
                lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewLocalDrivingLicense).ApplicationFees.ToString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            }
            else
            {
                lblAddEditLocalDLApplication.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void _LoadData()
        {
            _LDLApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_LDLApplicationID);

            if (_LDLApplication == null)
            {
                MessageBox.Show("This form will be closed because No Local Driving License Application with ID = " + _LDLApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlPersonCardWithFilter1.LoadPersonInfo(_LDLApplication.ApplicantPersonID);
            lblDLApplicationID.Text = _LDLApplication.LocalDrivingLicenseApplicationID.ToString();
            lblApplicationDate.Text = _LDLApplication.ApplicationDate.ToShortDateString();
            lblApplicationFees.Text = _LDLApplication.PaidFees.ToString();

            clsLicenseClass licenseClass = clsLicenseClass.Find(_LDLApplication.LicenseClassID);
            if (licenseClass != null)
                cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(licenseClass.ClassName);

            clsUser createdByUser = clsUser.FindByUserID(_LDLApplication.CreatedByUserID);
            lblCreatedBy.Text = createdByUser != null ? createdByUser.UserName : "[Unknown]";
        }

        private void _PrepareApplicationObject()
        {
            if (_Mode == enMode.AddNew)
            {
                _LDLApplication.ApplicantPersonID = ctrlPersonCardWithFilter1.PersonID;
                _LDLApplication.ApplicationDate = DateTime.Now;
                _LDLApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.NewLocalDrivingLicense;
                _LDLApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
                _LDLApplication.PaidFees = Convert.ToDecimal(lblApplicationFees.Text);
                _LDLApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            }

            _LDLApplication.LastStatusDate = DateTime.Now;
            _LDLApplication.LicenseClassID = clsLicenseClass.FindByClassName(cbLicenseClass.Text.Trim()).LicenseClassID;

        }
            
        private bool _IsApplicationValid()
        {
            int SelectLicenseID = clsLicenseClass.FindByClassName(cbLicenseClass.Text.Trim()).LicenseClassID;

            int activeApplicationID = clsLocalDrivingLicenseApplication.GetActiveApplicationIDForLicenseClass(ctrlPersonCardWithFilter1.PersonID,
                                                                clsApplication.enApplicationType.NewLocalDrivingLicense, SelectLicenseID);

            if (activeApplicationID != -1)
            {
                MessageBox.Show($"Choose another License Class, the selected Person Already have an active application for the selected class with id = {activeApplicationID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            int activeLicenseID = clsLicense.GetActiveLicenseIDByPersonID(ctrlPersonCardWithFilter1.PersonID, SelectLicenseID);

            if (activeLicenseID != -1)
            {
                MessageBox.Show($"Choose another License Class, the selected Person already holds a license for this class.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                tcNewLocalDLApplication.SelectedIndex = 1;
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                return;
            }

            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please first choose a person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
                return;
            }
            else
            {
                tcNewLocalDLApplication.SelectedTab = tpApplicationInfo;
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid! Hover over the red icon(s) to see the error.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_IsApplicationValid())
                return;

            _PrepareApplicationObject();

            if (_LDLApplication.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LDLApplicationID = _LDLApplication.LocalDrivingLicenseApplicationID;
                lblDLApplicationID.Text = _LDLApplicationID.ToString();

                _Mode = enMode.Update;
                ctrlPersonCardWithFilter1.FilterEnabled = false;
                lblAddEditLocalDLApplication.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";
            }
            else
            {
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }
    }
}
