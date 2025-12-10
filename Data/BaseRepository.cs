using MySql.Data.MySqlClient;

namespace CarRentalSystem.Data
{
    public abstract class BaseRepository
    {
        protected MySqlConnection GetConnection() => DB.GetConnection();

        protected MySqlCommand CreateCommand(MySqlConnection conn, string sql)
        {
            var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            return cmd;
        }
    }
}
