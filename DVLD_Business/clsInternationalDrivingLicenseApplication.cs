using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsInternationalDrivingLicenseApplication : clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo;
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }

        public clsInternationalDrivingLicenseApplication() : base()
        {
            this.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now.AddYears(1);
            this.IsActive = true;

            Mode = enMode.AddNew;
        }

        private clsInternationalDrivingLicenseApplication(
            int InternationalLicenseID, int ApplicationID, int DriverID,
                int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate,
                bool IsActive, int CreatedByUserID, int ApplicantPersonID, DateTime ApplicationDate,
                int ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate, decimal PaidFees)

            : base(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus,
                  LastStatusDate, PaidFees, CreatedByUserID)
        {

            this.InternationalLicenseID = InternationalLicenseID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;

            this.DriverInfo = clsDriver.Find(this.DriverID);

            Mode = enMode.Update;
        }

        private bool _AddNewInternationalDrivingLicenseApplication()
        {
            this.InternationalLicenseID = clsInternationalDrivingLicenseApplicationDataAccess.AddNewInternationalDrivingLicenseApplication
                (this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate,
                this.ExpirationDate, this.IsActive, this.CreatedByUserID);

            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateInternationalDrivingLicenseApplication()
        {
            return clsInternationalDrivingLicenseApplicationDataAccess.UpdateInternationalDrivingLicenseApplication
                (this.InternationalLicenseID, this.ApplicationID, this.DriverID ,this.IssuedUsingLocalLicenseID,
                this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
        }

        public static clsInternationalDrivingLicenseApplication Find(int InternationalLicenseID)

        {
            int ApplicationID = -1, IssuedUsingLocalLicenseID = -1, DriverID = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            bool IsActive = false;


            bool IsFound = clsInternationalDrivingLicenseApplicationDataAccess.GetInternationalDrivingLicenseApplicationInfoByID(
                InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID,
                ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID);

            if (IsFound)
            {
                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);

                if (Application == null)
                    return null;

                return new clsInternationalDrivingLicenseApplication(
                    InternationalLicenseID, Application.ApplicationID, DriverID, IssuedUsingLocalLicenseID,
                    IssueDate, ExpirationDate, IsActive, Application.CreatedByUserID, Application.ApplicantPersonID,
                    Application.ApplicationDate,Application.ApplicationTypeID,Application.ApplicationStatus,
                    Application.LastStatusDate, Application.PaidFees) ;
            }
            else
                return null;
        }

        public static clsInternationalDrivingLicenseApplication FindByApplicationID(int ApplicationID)

        {
            int InternationalLicenseID = -1, IssuedUsingLocalLicenseID = -1, DriverID = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            bool IsActive = false;


            bool IsFound = clsInternationalDrivingLicenseApplicationDataAccess.GetInternationalDrivingLicenseApplicationInfoByApplicationID(
                ApplicationID, ref InternationalLicenseID, ref DriverID, ref IssuedUsingLocalLicenseID,
                ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID);

            if (IsFound)
            {
                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);

                if (Application == null)
                    return null;

                return new clsInternationalDrivingLicenseApplication(
                    InternationalLicenseID, Application.ApplicationID, DriverID, IssuedUsingLocalLicenseID,
                    IssueDate, ExpirationDate, IsActive, Application.CreatedByUserID, Application.ApplicantPersonID,
                    Application.ApplicationDate, Application.ApplicationTypeID, Application.ApplicationStatus,
                    Application.LastStatusDate, Application.PaidFees);
            }
            else
                return null;
        }

        public bool Save()
        {
            base.Mode = (clsApplication.enMode)this.Mode;

            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalDrivingLicenseApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateInternationalDrivingLicenseApplication();
            }

            return false;
        }

        public static DataTable GetAllInternationalDrivingLicenseApplications()
        {
            return clsInternationalDrivingLicenseApplicationDataAccess.GetAllInternationalDrivingLicenseApplications();
        }

        public static DataTable GetAllInternationalLicensesByDriverID(int DriverID)
        {
            return clsInternationalDrivingLicenseApplicationDataAccess.GetAllInternationalLicensesByDriverID(DriverID);
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalDrivingLicenseApplicationDataAccess.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

    }
}
