using MySql.Data.MySqlClient;

namespace CarRentalSystem.Data
{
    public static class DB
    {
        private static readonly string connectionString =
            "server=localhost;user id=root;password=;database=carrental;charset=utf8;";

        public static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
