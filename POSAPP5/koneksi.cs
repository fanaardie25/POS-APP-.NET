using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace POSAPP5
{
    internal class koneksi
    {
        private string connectionString = @"Data Source=DESKTOP-9GR4NQ3\SQLEXPRESS;Initial Catalog=HovSedhepDatabase;Integrated Security=True;TrustServerCertificate=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
