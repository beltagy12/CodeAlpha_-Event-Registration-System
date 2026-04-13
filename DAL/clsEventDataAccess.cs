using Microsoft.Data.SqlClient;
using System.Data;

namespace DVLD_DataAccess
{
    public static class clsEventDataAccess
    {
        public static DataTable GetAllEvents()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Events ORDER BY EventDate ASC";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows) dt.Load(reader);
                        }
                    }
                    catch { }
                }
            }
            return dt;
        }

        public static bool GetEventInfoByID(int EventID, ref string Title, ref string Description,
            ref DateTime EventDate, ref string Location, ref int MaxCapacity, ref int CurrentOccupancy)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Events WHERE EventID = @EventID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EventID", EventID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                Title = reader["Title"] != DBNull.Value ? (string)reader["Title"] : "";
                                Description = reader["Description"] != DBNull.Value ? (string)reader["Description"] : "";
                                EventDate = reader["EventDate"] != DBNull.Value ? (DateTime)reader["EventDate"] : DateTime.Now;
                                Location = reader["Location"] != DBNull.Value ? (string)reader["Location"] : "";
                                MaxCapacity = reader["MaxCapacity"] != DBNull.Value ? (int)reader["MaxCapacity"] : 0;
                                CurrentOccupancy = reader["CurrentOccupancy"] != DBNull.Value ? (int)reader["CurrentOccupancy"] : 0;
                            }
                        }
                    }
                    catch { isFound = false; }
                }
            }
            return isFound;
        }

        public static bool UpdateOccupancy(int EventID, int Amount)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "UPDATE Events SET CurrentOccupancy = CurrentOccupancy + @Amount WHERE EventID = @EventID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Amount", Amount);
                    command.Parameters.AddWithValue("@EventID", EventID);
                    try { connection.Open(); rowsAffected = command.ExecuteNonQuery(); }
                    catch { }
                }
            }
            return (rowsAffected > 0);
        }
    }
}