using MySql.Data.MySqlClient;
using CarRentalSystem.Models;

namespace CarRentalSystem.Data;

public class LocationsRepository
{
    public List<Location> GetAll()
    {
        var list = new List<Location>();

        using var con = DB.GetConnection();
        con.Open();

        const string q = "SELECT id, name, address, city, country FROM locations";

        using var cmd = new MySqlCommand(q, con);
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new Location
            {
                Id = r.GetInt32("id"),
                Name = r.GetString("name"),
                Address = r.GetString("address"),
                City = r.GetString("city"),
                Country = r.GetString("country")
            });
        }

        return list;
    }

    public void Add(Location l)
    {
        using var con = DB.GetConnection();
        con.Open();

        const string q = @"
INSERT INTO locations (name, address, city, country)
VALUES (@n,@a,@c,@co);";

        using var cmd = new MySqlCommand(q, con);
        cmd.Parameters.AddWithValue("@n", l.Name);
        cmd.Parameters.AddWithValue("@a", l.Address);
        cmd.Parameters.AddWithValue("@c", l.City);
        cmd.Parameters.AddWithValue("@co", l.Country);
        cmd.ExecuteNonQuery();
    }

    public void Update(Location l)
    {
        using var con = DB.GetConnection();
        con.Open();

        const string q = @"
UPDATE locations SET
    name=@n,
    address=@a,
    city=@c,
    country=@co
WHERE id=@id;";

        using var cmd = new MySqlCommand(q, con);
        cmd.Parameters.AddWithValue("@n", l.Name);
        cmd.Parameters.AddWithValue("@a", l.Address);
        cmd.Parameters.AddWithValue("@c", l.City);
        cmd.Parameters.AddWithValue("@co", l.Country);
        cmd.Parameters.AddWithValue("@id", l.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var con = DB.GetConnection();
        con.Open();

        const string q = "DELETE FROM locations WHERE id=@id";

        using var cmd = new MySqlCommand(q, con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
