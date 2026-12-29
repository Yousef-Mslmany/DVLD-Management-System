using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicense
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public enum enIssueReason { FirstTime = 1, Renew = 2,
            ReplacementForDamaged = 3, ReplacementForLost = 4}

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicensesClass { get; set; }
        public clsLicenseClass LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Note { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string IssueReasonText
        {
            get { return GetIssueReasonText(this.IssueReason); }
        }
        public clsDetainedLicense DetainedInfo { get; set; }
        public int CreatedByUserID { get; set; }
        public clsDriver DriverInfo { get; set; }
        public bool IsDetainedInfo
        {
            get { return clsDetainedLicense.IsDetainedLicenseExist(this.LicenseID); }
        }


        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicensesClass = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Note = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }


        private clsLicense(int LicenseID, int ApplicationID, int DriverID,
                            int LicensesClass, DateTime IssueDate, DateTime ExpirationDate,
                            string Note, decimal PaidFees, bool IsActive, enIssueReason IssueReason,
                            int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicensesClass = LicensesClass;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Note = Note;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;

            this.DriverInfo = clsDriver.Find(this.DriverID);
            this.LicenseClassInfo = clsLicenseClass.Find(this.LicensesClass);
            this.DetainedInfo = clsDetainedLicense.FindByLicenseID(this.LicenseID);

            Mode = enMode.Update;
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicensesDataAccess.AddNewLicense(this.ApplicationID, this.DriverID,
                                                   this.LicensesClass, this.IssueDate, this.ExpirationDate,
                                                   this.Note, this.PaidFees, this.IsActive, (byte)this.IssueReason,
                                                   this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicensesDataAccess.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID,
                                                   this.LicensesClass, this.IssueDate, this.ExpirationDate,
                                                   this.Note, this.PaidFees, this.IsActive, (byte)this.IssueReason,
                                                   this.CreatedByUserID);
        }

        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1, DriverID = -1;
            int LicensesClass = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Note = ""; byte IssueReason = 0;
            decimal PaidFees = 0; bool IsActive = false;

            if (clsLicensesDataAccess.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID,
                                ref LicensesClass, ref IssueDate, ref ExpirationDate, ref Note, ref PaidFees,
                                ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                clsLicense License = new clsLicense(LicenseID, ApplicationID, DriverID,
                                                 LicensesClass, IssueDate, ExpirationDate, Note, PaidFees,
                                                IsActive, (enIssueReason)IssueReason, CreatedByUserID);

                License.DriverInfo = clsDriver.Find(DriverID);
                return License;
            }
            else
                return null;

        }

        public static clsLicense FindByApplicationID(int ApplicationID)
        {
            int LicenseID = -1, DriverID = -1;
            int LicensesClass = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Note = ""; byte IssueReason = 0;
            decimal PaidFees = 0; bool IsActive = false;

            if (clsLicensesDataAccess.GetLicenseInfoByApplicationID(ApplicationID, ref LicenseID, ref DriverID,
                                ref LicensesClass, ref IssueDate, ref ExpirationDate, ref Note, ref PaidFees,
                                ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                clsLicense License = new clsLicense(LicenseID, ApplicationID, DriverID,
                                 LicensesClass, IssueDate, ExpirationDate, Note, PaidFees,
                                IsActive, (enIssueReason)IssueReason, CreatedByUserID);

                License.DriverInfo = clsDriver.Find(DriverID);

                return License;
            }
            else
            {
                return null;
            }

        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return clsLicensesDataAccess.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateLicense();

            }
            return false;
        }

        public static DataTable GetLocalLicenseHistory(int Driver)
        {
            return clsLicensesDataAccess.GetAllLocalLicensesByDriverID(Driver);
        }

        public static bool IsLicenseExist(int LicenseID)
        {
            return clsLicensesDataAccess.IsLicenseExist(LicenseID);
        }

        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClassID)
        {
            return (GetActiveLicenseIDByPersonID(PersonID, LicenseClassID) != -1);
        }

        public string GetIssueReasonText(enIssueReason IssueReason)
        {
            switch(IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.Renew:
                    return "Renew";
                case enIssueReason.ReplacementForDamaged:
                    return "Replacement for Damaged";
                case enIssueReason.ReplacementForLost:
                    return "Replacement for Lost";
                default:
                    return "First Time";
            }
        }

        public bool IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }

        public bool DeactivateCurrentLicense()
        {
            return clsLicensesDataAccess.ChangeLicenseActiveStatus(this.LicenseID, false);
        }

        public int Detain(decimal FineFees, int CreatedByUserID)
        {
            clsDetainedLicense detainedLicense = new clsDetainedLicense();

            detainedLicense.LicenseID = this.LicenseID;
            detainedLicense.DetainDate = DateTime.Now;
            detainedLicense.FineFees = FineFees;
            detainedLicense.CreatedByUserID = CreatedByUserID;
            detainedLicense.IsReleased = false;
            detainedLicense.ReleaseDate = DateTime.MinValue;
            detainedLicense.ReleasedByUserID = -1;
            detainedLicense.ReleaseApplicationID = -1;

            if (!detainedLicense.Save())
            {
                return -1;
            }

            return detainedLicense.DetainID;
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID) 
        {
            if (this.DetainedInfo == null)
                return false;

            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).ApplicationFees;
            Application.CreatedByUserID = ReleasedByUserID;

            if (!Application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = Application.ApplicationID;

            return this.DetainedInfo.ReleaseDetainedLicense(ReleasedByUserID, Application.ApplicationID);

        }

        public clsLicense RenewLicense(string Notes, int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicenseService;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicenseService).ApplicationFees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicensesClass = this.LicensesClass;
            NewLicense.IssueDate = DateTime.Now;

            int DefaultValidityLength = this.LicenseClassInfo.DefaultValidityLength;

            NewLicense.ExpirationDate = DateTime.Now.AddYears(DefaultValidityLength);
            NewLicense.Note = Notes;
            NewLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.CreatedByUserID = CreatedByUserID;


            if (!NewLicense.Save())
            {
                return null;
            }

            DeactivateCurrentLicense();

            return NewLicense;
        }

        public clsLicense Replace(enIssueReason IssueReason, int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;

            Application.ApplicationTypeID = (IssueReason == enIssueReason.ReplacementForDamaged) ?
                (int)clsApplication.enApplicationType.ReplacementForADamagedDrivingLicense :
                (int)clsApplication.enApplicationType.ReplacementForALostDrivingLicense;

            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find(Application.ApplicationTypeID).ApplicationFees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicensesClass = this.LicensesClass;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = this.ExpirationDate;
            NewLicense.Note = this.Note;
            NewLicense.PaidFees = 0;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = IssueReason;
            NewLicense.CreatedByUserID = CreatedByUserID;



            if (!NewLicense.Save())
            {
                return null;
            }

            DeactivateCurrentLicense();

            return NewLicense;
        }



    }
}
