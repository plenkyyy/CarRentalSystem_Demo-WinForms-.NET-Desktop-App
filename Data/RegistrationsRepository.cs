using CarRentalSystem.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace CarRentalSystem.Data
{
    public class RegistrationsRepository : BaseRepository
    {
        public List<Registration> GetAll()
        {
            var list = new List<Registration>();

            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM registrations");

            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));

            return list;
        }

        public List<Registration> GetByCar(int carId)
        {
            var list = new List<Registration>();

            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM registrations WHERE carId=@c ORDER BY expirationDate DESC");
            cmd.Parameters.AddWithValue("@c", carId);

            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));

            return list;
        }

        public void Insert(Registration rData)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
                @"INSERT INTO registrations(carId, registrationDate, expirationDate, insuranceNumber, cost, comment)
                  VALUES(@car, @regDate, @exp, @ins, @cost, @comment)");

            cmd.Parameters.AddWithValue("@car", rData.CarId);
            cmd.Parameters.AddWithValue("@regDate", rData.RegistrationDate);
            cmd.Parameters.AddWithValue("@exp", rData.ExpirationDate);
            cmd.Parameters.AddWithValue("@ins", rData.InsuranceNumber);
            cmd.Parameters.AddWithValue("@cost", rData.Cost);
            cmd.Parameters.AddWithValue("@comment", rData.Comment);

            cmd.ExecuteNonQuery();
        }

        public Registration GetLatestForCar(int carId)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
                @"SELECT * FROM registrations 
                  WHERE carId=@c ORDER BY expirationDate DESC LIMIT 1");

            cmd.Parameters.AddWithValue("@c", carId);

            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }
        private Registration Map(MySqlDataReader r) => new Registration
        {
            Id = r.GetInt32("id"),
            CarId = r.GetInt32("carId"),
            RegistrationDate = r.GetDateTime("registrationDate"),
            ExpirationDate = r.GetDateTime("expirationDate"),
            InsuranceNumber = r.GetString("insuranceNumber"),
            Cost = r.GetDecimal("cost"),
            Comment = r.GetString("comment")
        };
    }
}
