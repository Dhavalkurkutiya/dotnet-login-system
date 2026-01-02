using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace AuthApp.Data
{
    internal class DbContext
    {
        private readonly string conectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=AuthAppDb;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\"";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(conectionstring);
        }

    }
}
