using DVLD_DataAccess;
using System.Data;

namespace Event_Registration_System.BLL
{
    public class clsEvent
    {
        public int EventID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public int MaxCapacity { get; set; }
        public int CurrentOccupancy { get; set; }

        public clsEvent() { }

        private clsEvent(int ID, string Title, string Desc, DateTime Date, string Loc, int Max, int Current)
        {
            this.EventID = ID;
            this.Title = Title;
            this.Description = Desc;
            this.EventDate = Date;
            this.Location = Loc;
            this.MaxCapacity = Max;
            this.CurrentOccupancy = Current;
        }

        public static DataTable GetAllEvents()
        {
            return clsEventDataAccess.GetAllEvents();
        }

        public static clsEvent Find(int EventID)
        {
            string Title = "", Desc = "", Loc = "";
            DateTime Date = DateTime.Now;
            int Max = 0, Current = 0;

            if (clsEventDataAccess.GetEventInfoByID(EventID, ref Title, ref Desc, ref Date, ref Loc, ref Max, ref Current))
                return new clsEvent(EventID, Title, Desc, Date, Loc, Max, Current);
            else
                return null;
        }
    }
}