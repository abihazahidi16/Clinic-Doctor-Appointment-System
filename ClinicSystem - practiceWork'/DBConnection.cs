using System.Data.SqlClient;

namespace ClinicSystem
{
    public static class DBConnection
    {
        public static string ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=ClinicDB;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}