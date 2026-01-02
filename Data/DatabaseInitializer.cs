using System;
using System.Data.SqlClient;

namespace AuthApp.Data
{
    internal class DatabaseInitializer
    {
        private const string MasterConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=False;";
        private const string DatabaseName = "AuthAppDb";

        public static void Initialize()
        {
            CreateDatabaseIfNotExists();
            CreateTablesIfNotExists();
        }

        private static void CreateDatabaseIfNotExists()
        {
            using (SqlConnection conn = new SqlConnection(MasterConnectionString))
            {
                conn.Open();
                string checkDbQuery = $"SELECT database_id FROM sys.databases WHERE Name = '{DatabaseName}'";
                SqlCommand checkCmd = new SqlCommand(checkDbQuery, conn);
                
                var result = checkCmd.ExecuteScalar();
                
                if (result == null)
                {
                    string createDbQuery = $"CREATE DATABASE {DatabaseName}";
                    SqlCommand createCmd = new SqlCommand(createDbQuery, conn);
                    createCmd.ExecuteNonQuery();
                    Console.WriteLine($"Database '{DatabaseName}' created successfully.");
                }
            }
        }

        private static void CreateTablesIfNotExists()
        {
            DbContext db = new DbContext();
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                
                string createTableQuery = @"
                    IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
                    BEGIN
                        CREATE TABLE Users (
                            Id INT PRIMARY KEY IDENTITY(1,1),
                            username NVARCHAR(100) NOT NULL UNIQUE,
                            password NVARCHAR(100) NOT NULL,
                            role NVARCHAR(50) NOT NULL
                        )
                    END";
                
                SqlCommand cmd = new SqlCommand(createTableQuery, conn);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Users table ready.");
            }
        }
    }
}
