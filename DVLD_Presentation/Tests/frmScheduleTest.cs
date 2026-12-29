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

namespace DVLD.Test
{
    public partial class frmScheduleTest : Form
    {
        int _LDLAppID = -1,  _TestAppointmentID = -1;
        clsTestType.enTestType _TestTypeID;

        public frmScheduleTest(int LDLAppID, clsTestType.enTestType TestTypeID, int TestAppointmentID)
        {
            InitializeComponent();

            _LDLAppID = LDLAppID;
            _TestTypeID = TestTypeID;
            _TestAppointmentID = TestAppointmentID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.LoadScheduleTestByLocalDrivingAppID(_LDLAppID, _TestTypeID, _TestAppointmentID);
        }
    }
}
