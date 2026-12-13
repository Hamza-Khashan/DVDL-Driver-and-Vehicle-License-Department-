using System;
using System.Data;
using System.Data.SqlClient;
using Models;

namespace DataAccessLayer
{
    public class UserDAL
    {
        public static DataTable GetUsers()
        {
            DataTable dt = new DataTable();
            const string query = @"SELECT u.UserID, u.PersonID,
                                          p.FirstName + ' ' + p.SecondName + ISNULL(' ' + p.ThirdName, '') + ' ' + p.LastName AS FullName,
                                          u.UserName, u.IsActive
                                   FROM Users u
                                   INNER JOIN People p ON u.PersonID = p.PersonID";
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        dt.Load(reader);
                }
            }
            catch (Exception ex) { clsDataAccessSettings.LogError("GetUsers", ex); }
            return dt;
        }
        public static bool GetUserByID(int userID, ref stUser user)
        {
            return _Find("UserID", userID, ref user);
        }

        public static bool GetUserByUserName(string userName, ref stUser user)
        {
            return _Find("UserName", userName, ref user);
        }

        public static bool GetUserByPersonID(int personID, ref stUser user)
        {
            return _Find("PersonID", personID, ref user);
        }

        public static int AddNewUser(ref stUser user)
        {
            const string query = @"INSERT INTO Users (PersonID, UserName, Password, IsActive)
                                   VALUES (@PersonID, @UserName, @Password, @IsActive);
                                   SELECT SCOPE_IDENTITY();";
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonID", user.PersonID);
                    cmd.Parameters.AddWithValue("@UserName", user.UserName);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                    conn.Open();
                    user.UserID = Convert.ToInt32(cmd.ExecuteScalar());
                    return user.UserID;
                }
            }
            catch (Exception ex) { clsDataAccessSettings.LogError("AddNewUser", ex); }
            return -1;
        }

        // The password is not touched here; use UpdatePassword for that.
        public static bool UpdateUser(ref stUser user)
        {
            const string query = @"UPDATE Users SET PersonID = @PersonID, UserName = @UserName, IsActive = @IsActive
                                   WHERE UserID = @UserID";
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonID", user.PersonID);
                    cmd.Parameters.AddWithValue("@UserName", user.UserName);
                    cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                    cmd.Parameters.AddWithValue("@UserID", user.UserID);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex) { clsDataAccessSettings.LogError("UpdateUser", ex); }
            return false;
        }

        public static bool UpdatePassword(int userID, string passwordHash)
        {
            return _ExecuteNonQuery("UPDATE Users SET Password = @Password WHERE UserID = @UserID",
                                    "UpdatePassword", ("@Password", passwordHash), ("@UserID", userID));
        }

        public static bool DeleteUser(int userID)
        {
            return _ExecuteNonQuery("DELETE FROM Users WHERE UserID = @UserID",
                                    "DeleteUser", ("@UserID", userID));
        }

        public static bool IsUserNameExist(string userName, int userIDToExclude)
        {
            return _Exists("UserName", userName, userIDToExclude);
        }

        public static bool IsPersonAlreadyUser(int personID, int userIDToExclude)
        {
            return _Exists("PersonID", personID, userIDToExclude);
        }

        // 'column' is always a constant passed from this class, never user input.
        private static bool _Find(string column, object value, ref stUser user)
        {
            string query = "SELECT * FROM Users WHERE " + column + " = @Value";
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Value", value);
                    conn.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                            return false;

                        user.UserID = (int)r["UserID"];
                        user.PersonID = (int)r["PersonID"];
                        user.UserName = (string)r["UserName"];
                        user.Password = (string)r["Password"];
                        user.IsActive = (bool)r["IsActive"];
                        return true;
                    }
                }
            }
            catch (Exception ex) { clsDataAccessSettings.LogError("Find user by " + column, ex); }
            return false;
        }

        private static bool _Exists(string column, object value, int userIDToExclude)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE " + column + " = @Value AND UserID <> @UserID";
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Value", value);
                    cmd.Parameters.AddWithValue("@UserID", userIDToExclude);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch (Exception ex) { clsDataAccessSettings.LogError("User exists by " + column, ex); }
            return false;
        }

        private static bool _ExecuteNonQuery(string query, string source, params (string name, object value)[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.name, p.value);
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex) { clsDataAccessSettings.LogError(source, ex); }
            return false;
        }
    }
}
