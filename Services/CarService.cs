using CarRentalSystem.Data;
using CarRentalSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarRentalSystem.Services
{
    public class CarService
    {
        private readonly CarsRepository repo;

        public CarService()
        {
            repo = new CarsRepository();
        }

        public List<Car> GetAll() => repo.GetAll();

        public Car GetById(int id) => repo.GetById(id);

        public bool AddCar(Car car, User loggedUser, out string error)
        {
            error = "";

            if (loggedUser.RoleId != 1) // 1 = SuperAdmin
            {
                error = "Samo superadmin može dodavati vozila.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(car.LicensePlate))
            {
                error = "Registracija je obavezna.";
                return false;
            }

            var all = repo.GetAll();

            if (all.Any(x => x.LicensePlate == car.LicensePlate))
            {
                error = "Vozilo s ovom registarskom oznakom već postoji.";
                return false;
            }

            if (car.Year < 2000 || car.Year > DateTime.Now.Year + 1)
            {
                error = "Godina vozila nije ispravna.";
                return false;
            }

            repo.Insert(car);
            return true;
        }

        public bool UpdateCar(Car car, User loggedUser, out string error)
        {
            error = "";

            if (loggedUser.RoleId > 2)
            {
                error = "Radnici ne mogu uređivati vozila. Samo admin ili superadmin.";
                return false;
            }

            repo.Update(car);
            return true;
        }

        public bool DeleteCar(int id, User loggedUser, out string error)
        {
            error = "";

            if (loggedUser.RoleId != 1)
            {
                error = "Samo superadmin može brisati vozila.";
                return false;
            }

            repo.Delete(id);
            return true;
        }

        public void SetStatus(int carId, string status)
        {
            repo.UpdateStatus(carId, status);
        }

        public List<Car> GetCarsForRegistrationReminder()
        {
            return repo.GetAll()
                .Where(c => (c.RegistrationExpiration - DateTime.Now).TotalDays <= 21)
                .ToList();
        }
    }
}
