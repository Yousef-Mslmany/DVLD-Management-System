using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTestType
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public enum enTestType
        {
            VisionTest = 1,
            WrittenTest = 2,
            PracticalStreetTest = 3
        }

        public enTestType ID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription {  get; set; }
        public decimal TestTypeFees { get; set; }


        public clsTestType()
        {
            this.ID = enTestType.VisionTest;
            this.TestTypeTitle = "";
            this.TestTypeDescription = "";
            this.TestTypeFees = 0;

            Mode = enMode.AddNew;
        }

        private clsTestType(int ID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            this.ID = enTestType.VisionTest;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestTypeFees = TestTypeFees;

            Mode = enMode.Update;
        }

        private bool _AddNewTestType()
        {
            int newID = clsTestTypeDataAccess.AddNewTestType(this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);

            if (newID != -1)
            {
                this.ID = (enTestType)newID;
                return true;
            }

            return false;
        }

        private bool _UpdateTestType()
        {
            return clsTestTypeDataAccess.UpdateTestType((int)this.ID, this.TestTypeTitle,this.TestTypeDescription, this.TestTypeFees);
        }

        public static clsTestType Find(enTestType TestTypeID)
        {
            string TestTypeTitle = "";
            string TestTypeDescription = "";
            decimal TestTypeFees = 0;

            if (clsTestTypeDataAccess.GetTestTypesInfoByID((int)TestTypeID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))

                return new clsTestType((int)TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            else
                return null;

        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypeDataAccess.GetAllTestTypes();
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateTestType();

            }
            return false;
        }

    }
}
