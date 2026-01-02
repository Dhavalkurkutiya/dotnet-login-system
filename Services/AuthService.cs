using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;


using AuthApp.Data;
using AuthApp.Models;
using System.Security.Cryptography.X509Certificates;

namespace AuthApp.Services
{
    internal class AuthService
    {
        DbContext db = new DbContext();

        public void Register(User user)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "INSERT INTO Users (username, password, role) VALUES (@username, @password, @role)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", user.username);
                cmd.Parameters.AddWithValue("@password", user.password);
                cmd.Parameters.AddWithValue("@role", user.role);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool Login(string username, string password)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username=@username AND Password=@password";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                con.Open();

                int result = (int)cmd.ExecuteScalar();

                return result > 0;
            }
        }
    }
}
