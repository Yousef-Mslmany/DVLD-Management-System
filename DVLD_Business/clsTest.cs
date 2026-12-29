using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTest
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }


        public clsTest()
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }


        private clsTest(int TestID, int TestAppointmentID, bool TestResult,
                                  string Notes, int CreatedByUserID)
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;

            Mode = enMode.Update;
        }

        private bool _AddNewTest()
        {
            this.TestID = clsTestDataAccess.AddNewTest(this.TestAppointmentID, this.TestResult,
                                                            this.Notes, this.CreatedByUserID);

            return (this.TestID != -1);
        }

        private bool _UpdateTest()
        {
            return clsTestDataAccess.UpdateTest(this.TestID, this.TestAppointmentID, this.TestResult,
                                                     this.Notes, this.CreatedByUserID);
        }

        public static clsTest Find(int TestID)
        {
            string Notes = "";
            bool TestResult = false;
            int TestAppointmentID = -1, CreatedByUserID = -1;

            if (clsTestDataAccess.GetTestInfoByID(TestID, ref TestAppointmentID, ref TestResult,
                                ref Notes, ref CreatedByUserID))

                return new clsTest(TestID, TestAppointmentID, TestResult,
                                        Notes, CreatedByUserID);
            else
                return null;

        }

        public static clsTest FindByTestAppointmentID(int TestAppointmentID)
        {
            string Notes = "";
            bool TestResult = false;
            int TestID = -1, CreatedByUserID = -1;

            if (clsTestDataAccess.GetTestInfoByTestAppointmentID(TestAppointmentID, ref TestID, ref TestResult,
                                ref Notes, ref CreatedByUserID))

                return new clsTest(TestID, TestAppointmentID, TestResult,
                                        Notes, CreatedByUserID);
            else
                return null;

        }

        public static int TotalTrials(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return clsTestDataAccess.GetTotalTrials(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTest())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateTest();

            }
            return false;
        }

        public static DataTable GetAllTests()
        {
            return clsTestDataAccess.GetAllTests();
        }

        public static int GetPassedTests(int LocalDrivingLicenseApplicationID)
        {
            return clsTestDataAccess.GetPassedTests(LocalDrivingLicenseApplicationID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            return GetPassedTests(LocalDrivingLicenseApplicationID) == (int)clsTestType.enTestType.PracticalStreetTest;
        }

        public static bool IsTestExist(int TestID)
        {
            return clsTestDataAccess.IsTestExist(TestID);
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return clsTestDataAccess.DoesPassTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }

    }
}
