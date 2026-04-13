using DVLD_DataAccess;
using System.Data;

namespace Event_Registration_System.BLL
{
    public class clsRegistration
    {
        public static int RegisterUser(int UserID, int EventID)
        {
            clsEvent Event = clsEvent.Find(EventID);
            if (Event == null) return -1;

            if (Event.CurrentOccupancy >= Event.MaxCapacity)
                return -2; 


            int RegID = clsRegistrationDataAccess.AddNewRegistration(UserID, EventID);

            if (RegID != -1)
            {
                clsEventDataAccess.UpdateOccupancy(EventID, 1);
            }

            return RegID;
        }

        public static DataTable GetUserRegistrations(int UserID)
        {
            return clsRegistrationDataAccess.GetUserRegistrations(UserID);
        }

        public static bool CancelRegistration(int RegistrationID, int EventID)
        {
            if (clsRegistrationDataAccess.CancelRegistration(RegistrationID))
            {
                return clsEventDataAccess.UpdateOccupancy(EventID, -1);
            }
            return false;
        }
    }
}