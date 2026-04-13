using Microsoft.Data.SqlClient;
using System.Data;

namespace DVLD_DataAccess
{
    public static class clsRegistrationDataAccess
    {
        public static int AddNewRegistration(int UserID, int EventID)
        {
            int RegistrationID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO Registrations (UserID, EventID, RegistrationDate, Status)
                                 VALUES (@UserID, @EventID, GETDATE(), 'Confirmed');
                                 SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@EventID", EventID);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                            RegistrationID = insertedID;
                    }
                    catch { }
                }
            }
            return RegistrationID;
        }

        public static DataTable GetUserRegistrations(int UserID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT R.RegistrationID, E.Title, E.EventDate, R.RegistrationDate, R.Status 
                                 FROM Registrations R 
                                 JOIN Events E ON R.EventID = E.EventID 
                                 WHERE R.UserID = @UserID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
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

        public static bool CancelRegistration(int RegistrationID)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "UPDATE Registrations SET Status = 'Cancelled' WHERE RegistrationID = @ID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", RegistrationID);
                    try { connection.Open(); rowsAffected = command.ExecuteNonQuery(); } catch { }
                }
            }
            return (rowsAffected > 0);
        }
    }
}