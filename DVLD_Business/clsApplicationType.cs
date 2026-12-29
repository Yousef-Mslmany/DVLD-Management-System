using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsApplicationType
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int ID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }


        public clsApplicationType()
        {
            this.ID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationFees = 0;

            Mode = enMode.AddNew;
        }

        private clsApplicationType(int ID, string ApplicationTypeTitle, decimal ApplicationFees)
        {
            this.ID = ID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationFees = ApplicationFees;

            Mode = enMode.Update;
        }

        private bool _AddNewApplication()
        {
            this.ID = clsApplicationTypeDataAccess.AddNewApplication(this.ApplicationTypeTitle, this.ApplicationFees);

            return (this.ID != -1);
        }

        private bool _UpdateApplication()
        {
            return clsApplicationTypeDataAccess.UpdateApplication(this.ID, this.ApplicationTypeTitle, this.ApplicationFees);
        }

        public static clsApplicationType Find(int ID)
        {
            string ApplicationTypeTitle = "";
            decimal ApplicationFees = 0;

            if (clsApplicationTypeDataAccess.GetApplicationTypeInfoByID(ID, ref ApplicationTypeTitle, ref ApplicationFees))

                return new clsApplicationType(ID, ApplicationTypeTitle, ApplicationFees);
            else
                return null;

        }

        public static clsApplicationType Find(string ApplicationTypeTitle)
        {
            int ApplicationTypeID = -1;
            decimal ApplicationFees = 0;

            if (clsApplicationTypeDataAccess.GetApplicationTypeInfoByTitle(ApplicationTypeTitle, ref ApplicationTypeID, ref ApplicationFees))

                return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            else
                return null;

        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeDataAccess.GetAllApplicationTypes();
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateApplication();

            }
            return false;
        }


    }
}
