namespace CarRentalSystem.Models
{
    public class Customer
    {
        public int Id { get; set; }

        // Podaci o klijentu
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string OIB { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        // Podaci o adresi
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
    }
}
