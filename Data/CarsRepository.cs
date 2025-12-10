using CarRentalSystem.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System;

namespace CarRentalSystem.Data
{
    public class CarsRepository : BaseRepository
    {
        public List<Car> GetAll()
        {
            var list = new List<Car>();

            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM cars");

            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));

            return list;
        }

        public Car GetById(int id)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM cars WHERE id=@id");
            cmd.Parameters.AddWithValue("@id", id);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return Map(r);
        }

        public void Insert(Car car)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
            @"INSERT INTO cars(brand,model,licensePlate,year,mileage,status,registrationExpiration,imagePath)
              VALUES(@brand,@model,@lp,@year,@mileage,@status,@reg,@img)");

            cmd.Parameters.AddWithValue("@brand", car.Brand);
            cmd.Parameters.AddWithValue("@model", car.Model);
            cmd.Parameters.AddWithValue("@lp", car.LicensePlate);
            cmd.Parameters.AddWithValue("@year", car.Year);
            cmd.Parameters.AddWithValue("@mileage", car.Mileage);
            cmd.Parameters.AddWithValue("@status", car.Status);
            cmd.Parameters.AddWithValue("@reg", car.RegistrationExpiration);
            cmd.Parameters.AddWithValue("@img", car.ImagePath);

            cmd.ExecuteNonQuery();
        }

        public void Update(Car car)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
            @"UPDATE cars SET 
                brand=@brand, model=@model, licensePlate=@lp,
                year=@year, mileage=@mileage, status=@status,
                registrationExpiration=@reg, imagePath=@img
              WHERE id=@id");

            cmd.Parameters.AddWithValue("@brand", car.Brand);
            cmd.Parameters.AddWithValue("@model", car.Model);
            cmd.Parameters.AddWithValue("@lp", car.LicensePlate);
            cmd.Parameters.AddWithValue("@year", car.Year);
            cmd.Parameters.AddWithValue("@mileage", car.Mileage);
            cmd.Parameters.AddWithValue("@status", car.Status);
            cmd.Parameters.AddWithValue("@reg", car.RegistrationExpiration);
            cmd.Parameters.AddWithValue("@img", car.ImagePath);
            cmd.Parameters.AddWithValue("@id", car.Id);

            cmd.ExecuteNonQuery();
        }

        public void UpdateStatus(int id, string status)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
                "UPDATE cars SET status=@status WHERE id=@id");

            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "DELETE FROM cars WHERE id=@id");
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        private Car Map(MySqlDataReader r)
        {
            return new Car
            {
                Id = r.GetInt32("id"),
                Brand = r.GetString("brand"),
                Model = r.GetString("model"),
                LicensePlate = r.GetString("licensePlate"),
                Year = r.GetInt32("year"),
                Mileage = r.GetInt32("mileage"),
                Status = r.GetString("status"),
                RegistrationExpiration = r.GetDateTime("registrationExpiration"),
                ImagePath = r.GetString("imagePath")
            };
        }
    }
}
