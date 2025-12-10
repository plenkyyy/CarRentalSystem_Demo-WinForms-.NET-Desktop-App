using CarRentalSystem.Data;
using CarRentalSystem.Models;
using System;
using System.Security.Cryptography;
using System.Text;

namespace CarRentalSystem.Services
{
    public class AuthService
    {
        private readonly UsersRepository usersRepo;

        public AuthService()
        {
            usersRepo = new UsersRepository();
        }

        public User Login(string login, string password, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                error = "Unesite korisničko ime / email i lozinku.";
                return null;
            }

            var user = usersRepo.GetByLogin(login);
            if (user == null)
            {
                error = "Korisnik nije pronađen ili lozinka nije ispravna.";
                return null;
            }

            var hash = HashPassword(password);

            if (!string.Equals(user.PasswordHash, hash, StringComparison.OrdinalIgnoreCase))
            {
                error = "Korisnik nije pronađen ili lozinka nije ispravna.";
                return null;
            }

            return user;
        }

        public string HashPassword(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes); 
        }
    }
}
