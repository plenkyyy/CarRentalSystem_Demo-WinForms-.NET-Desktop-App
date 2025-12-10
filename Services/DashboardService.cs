using MySql.Data.MySqlClient;
using CarRentalSystem.Data;

namespace CarRentalSystem.Services;

public class DashboardService
{
    public int GetCarsCount()
        => GetScalarCount("SELECT COUNT(*) FROM cars");

    public int GetCustomersCount()
        => GetScalarCount("SELECT COUNT(*) FROM customers");

    public int GetBookingsCount()
        => GetScalarCount("SELECT COUNT(*) FROM bookings");

    private int GetScalarCount(string sql)
    {
        using var con = DB.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(sql, con);
        var result = cmd.ExecuteScalar();
        return Convert.ToInt32(result);
    }
}
