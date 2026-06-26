using System.Data.SqlClient;

namespace WHMsystemDAL
{
    public static class ConnectionFactory
    {
        private static string ConnectionString = @"SERVER=.;Database=WHMSystemDb;Trusted_Connection=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
