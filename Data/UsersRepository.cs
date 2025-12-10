using CarRentalSystem.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace CarRentalSystem.Data
{
    public class UsersRepository : BaseRepository
    {
        // Dohvat po emailu
        public User GetByEmail(string email)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM users WHERE email = @email");
            cmd.Parameters.AddWithValue("@email", email);

            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        // ← bilo je bez ove zagrade

        // Dohvat po ID-u
        public User GetById(int id)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM users WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);

            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        // Svi korisnici
        public List<User> GetAll()
        {
            var list = new List<User>();
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM users");

            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));

            return list;
        }

        // Dodavanje korisnika
        public void Insert(User u)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, @"
                INSERT INTO users 
                (firstName, lastName, OIB, address, city, postalCode, phoneNumber, email, passwordHash, roleId)
                VALUES 
                (@fn, @ln, @oib, @addr, @city, @pc, @phone, @email, @pw, @role)");

            cmd.Parameters.AddWithValue("@fn", u.FirstName);
            cmd.Parameters.AddWithValue("@ln", u.LastName);
            cmd.Parameters.AddWithValue("@oib", u.OIB);
            cmd.Parameters.AddWithValue("@addr", u.Address);
            cmd.Parameters.AddWithValue("@city", u.City);
            cmd.Parameters.AddWithValue("@pc", u.PostalCode);
            cmd.Parameters.AddWithValue("@phone", u.PhoneNumber);
            cmd.Parameters.AddWithValue("@email", u.Email);
            cmd.Parameters.AddWithValue("@pw", u.PasswordHash);
            cmd.Parameters.AddWithValue("@role", u.RoleId);

            cmd.ExecuteNonQuery();
        }

        // Promjena uloge
        public void UpdateRole(int userId, int roleId)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "UPDATE users SET roleId = @role WHERE id = @id");
            cmd.Parameters.AddWithValue("@role", roleId);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        // Brisanje korisnika
        public void Delete(int id)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "DELETE FROM users WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // Login (po username ili email) – prilagođeno tvojoj tablici koja nema Username polje
        // Ako kasnije dodaš Username polje, samo ga dodaj u SELECT i Map
        public User GetByLogin(string login)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn, @"
                SELECT u.*, r.code AS RoleCode, r.name AS RoleName
                FROM users u
                LEFT JOIN roles r ON u.roleId = r.id
                WHERE u.email = @login
                LIMIT 1");

            cmd.Parameters.AddWithValue("@login", login);

            using var r = cmd.ExecuteReader();
            if (!r(!r.Read())) return null;

            return new User
            {
                Id = r.GetInt32("id"),
                FirstName = r.GetString("firstName"),
                LastName = r.GetString("lastName"),
                OIB = r.GetString("OIB"),
                Address = r.GetString("address"),
                City = r.GetString("city"),
                PostalCode = r.GetString("postalCode"),
                PhoneNumber = r.GetString("phoneNumber"),
                Email = r.GetString("email"),
                PasswordHash = r.GetString("passwordHash"),
                RoleId = r.GetInt32("roleId"),
               
            };
        }

        private User Map(MySqlDataReader r)
        {
            return new User
            {
                Id = r.GetInt32("id"),
                FirstName = r.GetString("firstName"),
                LastName = r.GetString("lastName"),
                OIB = r.GetString("OIB"),
                Address = r.GetString("address"),
                City = r.GetString("city"),
                PostalCode = r.GetString("postalCode"),
                PhoneNumber = r.GetString("phoneNumber"),
                Email = r.GetString("email"),
                PasswordHash = r.GetString("passwordHash"),
                RoleId = r.GetInt32("roleId")
            };
        }
    } 
} 