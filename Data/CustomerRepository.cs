using CarRentalSystem.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace CarRentalSystem.Data
{
    public class CustomerRepository : BaseRepository
    {
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();

            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM customers");

            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));

            return list;
        }

        public Customer GetById(int id)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM customers WHERE id=@id");
            cmd.Parameters.AddWithValue("@id", id);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return Map(r);
        }

        public void Insert(Customer c)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
            @"INSERT INTO customers(firstName,lastName,OIB,phone,email,address,city,postalCode)
              VALUES(@fn,@ln,@oib,@phone,@mail,@addr,@city,@pc)");

            cmd.Parameters.AddWithValue("@fn", c.FirstName);
            cmd.Parameters.AddWithValue("@ln", c.LastName);
            cmd.Parameters.AddWithValue("@oib", c.OIB);
            cmd.Parameters.AddWithValue("@phone", c.Phone);
            cmd.Parameters.AddWithValue("@mail", c.Email);
            cmd.Parameters.AddWithValue("@addr", c.Address);
            cmd.Parameters.AddWithValue("@city", c.City);
            cmd.Parameters.AddWithValue("@pc", c.PostalCode);

            cmd.ExecuteNonQuery();
        }

        public void Update(Customer c)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
            @"UPDATE customers SET
                firstName=@fn,lastName=@ln,OIB=@oib,phone=@phone,email=@mail,
                address=@addr,city=@city,postalCode=@pc
              WHERE id=@id");

            cmd.Parameters.AddWithValue("@fn", c.FirstName);
            cmd.Parameters.AddWithValue("@ln", c.LastName);
            cmd.Parameters.AddWithValue("@oib", c.OIB);
            cmd.Parameters.AddWithValue("@phone", c.Phone);
            cmd.Parameters.AddWithValue("@mail", c.Email);
            cmd.Parameters.AddWithValue("@addr", c.Address);
            cmd.Parameters.AddWithValue("@city", c.City);
            cmd.Parameters.AddWithValue("@pc", c.PostalCode);
            cmd.Parameters.AddWithValue("@id", c.Id);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "DELETE FROM customers WHERE id=@id");
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        private Customer Map(MySqlDataReader r)
        {
            return new Customer
            {
                Id = r.GetInt32("id"),
                FirstName = r.GetString("firstName"),
                LastName = r.GetString("lastName"),
                OIB = r.GetString("OIB"),
                Phone = r.GetString("phone"),
                Email = r.GetString("email"),
                Address = r.GetString("address"),
                City = r.GetString("city"),
                PostalCode = r.GetString("postalCode")
            };
        }
    }
}
