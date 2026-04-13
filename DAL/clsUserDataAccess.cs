using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DVLD_DataAccess
{
    public static class clsUserDataAccess
    {
        public static bool GetUserByID(int UserID, ref string FullName, ref string Email, ref string Role)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Users WHERE UserID = @UserID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                FullName = (string)reader["FullName"];
                                Email = (string)reader["Email"];
                                Role = (string)reader["Role"];
                            }
                        }
                    }
                    catch { isFound = false; }
                }
            }
            return isFound;
        }

        public static int AddNewUser(string FullName, string Email, string PasswordHash, string Role)
        {
            int UserID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"INSERT INTO Users (FullName, Email, PasswordHash, Role)
                                 VALUES (@FullName, @Email, @PasswordHash, @Role);
                                 SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FullName", FullName);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
                    command.Parameters.AddWithValue("@Role", Role);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                            UserID = insertedID;
                    }
                    catch { }
                }
            }
            return UserID;
        }
    }
}