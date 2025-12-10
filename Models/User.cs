namespace CarRentalSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        // Osnovni podaci
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string OIB { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Phone { get; set; }

        // Login podaci
        public string Email { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        // Uloga
        public int RoleId { get; set; }         // FK na Roles.Id
        public string RoleCode { get; set; }    // SUPERADMIN, ADMIN, USER
        public string RoleName { get; set; }    // Super administrator, Administrator, Zaposlenik
        public object PhoneNumber { get; internal set; }
    }
}