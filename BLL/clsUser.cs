using System;
using System.Data;
using DVLD_DataAccess;

namespace Event_Registration_System.BLL
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Password { get; set; } 

        public static clsUser Login(string email, string password)
        {
            int UserID = -1;
            string FullName = "", Role = "";

            return null;
        }

        public bool Save()
        {
            this.UserID = clsUserDataAccess.AddNewUser(this.FullName, this.Email, this.Password, this.Role);
            return (this.UserID != -1);
        }
        public clsUser()
        {
            this.UserID = -1;
            this.FullName = "";
            this.Email = "";
            this.Role = "User";
            Mode = enMode.AddNew;
        }

        private clsUser(int UserID, string FullName, string Email, string Role)
        {
            this.UserID = UserID;
            this.FullName = FullName;
            this.Email = Email;
            this.Role = Role;
            Mode = enMode.Update;
        }

        public static clsUser Find(int UserID)
        {
            string FullName = "", Email = "", Role = "";

            if (clsUserDataAccess.GetUserByID(UserID, ref FullName, ref Email, ref Role))
                return new clsUser(UserID, FullName, Email, Role);
            else
                return null;
        }
    }
}