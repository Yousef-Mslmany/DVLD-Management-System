using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public int PersonID { get; set; }

        public clsPerson PersonInfo;
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }


        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;

            Mode = enMode.AddNew;
        }


        private clsUser(int UserID, int PersonID, string UserName,
                                  string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;

            Mode = enMode.Update;
        }

        private bool _AddNewUser()
        {
            this.UserID = clsUserDataAccess.AddNewUser(this.PersonID, this.UserName,
                                                            this.Password, this.IsActive);

            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserDataAccess.UpdateUser(this.UserID, this.PersonID, this.UserName,
                                                     this.Password, this.IsActive);
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserDataAccess.DeleteUser(UserID);
        }

        public static clsUser FindByUserID(int UserID)
        {
            string UserName = "", Password = "";
            bool IsActive = false;
            int PersonID = -1;

            if (clsUserDataAccess.GetUserInfoByID(UserID, ref PersonID, ref UserName,
                                ref Password, ref IsActive))

                return new clsUser(UserID, PersonID, UserName,
                                        Password, IsActive);
            else
                return null;

        }

        public static clsUser FindByPersonID(int UserID)
        {
            string UserName = "", Password = "";
            bool IsActive = false;
            int PersonID = -1;

            if (clsUserDataAccess.GetUserInfoByPersonID(PersonID, ref UserID, ref UserName,
                                ref Password, ref IsActive))

                return new clsUser(UserID, PersonID, UserName,
                                        Password, IsActive);
            else
                return null;

        }


        public static clsUser FindByUserName(string UserName)
        {
            string Password = "";
            bool IsActive = false;
            DateTime DateOfBirth = DateTime.Now;
            int UserID = -1, PersonID = -1;

            if (clsUserDataAccess.GetUserInfoByUserName(UserName, ref UserID, ref PersonID,
                                ref Password, ref IsActive))

                return new clsUser(UserID, PersonID, UserName,
                                        Password, IsActive);
            else
                return null;

        }

        public static clsUser FindByUserNameAndPassword(string UserName, string Password)
        {
            bool IsActive = false;
            int UserID = -1, PersonID = -1;

            if (clsUserDataAccess.GetUserInfoByUserNameAndPassword(UserName, Password, ref UserID,
                                ref PersonID, ref IsActive))

                return new clsUser(UserID, PersonID, UserName,
                                        Password, IsActive);
            else
                return null;

        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateUser();

            }
            return false;
        }

        public static DataTable GetAllUsers()
        {
            return clsUserDataAccess.GetAllUsers();
        }

        public static bool IsUserExist(int UserID)
        {
            return clsUserDataAccess.IsUserExist(UserID);
        }

        public static bool IsUserExist(string UserName)
        {
            return clsUserDataAccess.IsUserExist(UserName);
        }

        public static bool PersonIsUser(int PersonID)
        {
            return clsUserDataAccess.IsUserExistForPersonID(PersonID);
        }
    }
}
