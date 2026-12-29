using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get { return (FirstName + " " + SecondName + " " + ThirdName + " " + LastName); }
        }
        public DateTime DateOfBirth { get; set; }
        public enGender Gender { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }

        public clsCountry CountryInfo;

        private string _ImagePath;

        public string ImagePath 
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }


        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gender = enGender.Male;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            Mode = enMode.AddNew;
        }


        private clsPerson(int PersonID, string NationalNo, string FirstName,
            string SecondName, string ThirdName, string LastName, DateTime DateOfBirth,
            enGender Gendor, string Address, string Phone, string Email,
            int NationalityCountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);

            Mode = enMode.Update;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonDataAccess.AddNewPerson(this.NationalNo,this.FirstName, this.SecondName, this.ThirdName,
                    this.LastName, this.DateOfBirth, (byte)this.Gender, this.Address,
                    this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPersonDataAccess.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName,
                    this.LastName, this.DateOfBirth, (byte)this.Gender, this.Address,
                    this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonDataAccess.DeletePerson(PersonID);
        }

        public static clsPerson Find(int PersonID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "",
                LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            byte Gendor = 0;
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;

            if (clsPersonDataAccess.GetPersonInfoByID(PersonID, ref NationalNo, ref FirstName,
                                ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth,
                                ref Gendor, ref Address, ref Phone, ref Email,
                                ref NationalityCountryID, ref ImagePath))

                return new clsPerson(PersonID, NationalNo, FirstName,
                                SecondName, ThirdName, LastName, DateOfBirth,
                                (enGender)Gendor, Address, Phone, Email,
                                NationalityCountryID, ImagePath);
            else
                return null;

        }

        public static clsPerson Find(string NationalNo)
        {
            string FirstName = "", SecondName = "", ThirdName = "",
                LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            byte Gendor = 0;
            DateTime DateOfBirth = DateTime.Now;
            int ID = -1 ,NationalityCountryID = -1;

            if (clsPersonDataAccess.GetPersonInfoByNationalNo(NationalNo, ref ID, ref FirstName,
                                ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth,
                                ref Gendor, ref Address, ref Phone, ref Email,
                                ref NationalityCountryID, ref ImagePath))

                return new clsPerson(ID, NationalNo, FirstName,
                                SecondName, ThirdName, LastName, DateOfBirth,
                                (enGender)Gendor, Address, Phone, Email,
                                NationalityCountryID, ImagePath);
            else
                return null;

        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdatePerson();

            }
            return false;
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonDataAccess.GetAllPeople();
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPersonDataAccess.IsPersonExist(PersonID);
        }

        public static bool IsPersonExist(string NationalNo)
        {
            return clsPersonDataAccess.IsPersonExist(NationalNo);
        }
    }
}
