using CarRentalSystem.Data;
using CarRentalSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace CarRentalSystem.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository repo;

        public CustomerService()
        {
            repo = new CustomerRepository();
        }

        public List<Customer> GetAll() => repo.GetAll();

        public Customer GetById(int id) => repo.GetById(id);

        public bool AddCustomer(Customer c, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(c.FirstName) || string.IsNullOrWhiteSpace(c.LastName))
            {
                error = "Ime i prezime su obavezni.";
                return false;
            }

            if (c.OIB.Length != 11 || !c.OIB.All(char.IsDigit))
            {
                error = "OIB mora imati 11 znamenki.";
                return false;
            }

            var all = repo.GetAll();
            if (all.Any(x => x.OIB == c.OIB))
            {
                error = "Klijent s ovim OIB-om već postoji.";
                return false;
            }

            repo.Insert(c);
            return true;
        }

        public bool UpdateCustomer(Customer c, out string error)
        {
            error = "";

            if (c.OIB.Length != 11)
            {
                error = "OIB nije ispravan.";
                return false;
            }

            repo.Update(c);
            return true;
        }

        public bool DeleteCustomer(int id, User user, out string error)
        {
            error = "";

            if (user.RoleId > 2)
            {
                error = "Samo admin i superadmin mogu brisati klijente.";
                return false;
            }

            repo.Delete(id);
            return true;
        }
    }
}
