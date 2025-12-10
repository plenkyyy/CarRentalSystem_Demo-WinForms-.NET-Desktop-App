using CarRentalSystem.Data;
using CarRentalSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarRentalSystem.Services
{
    public class NotificationService
    {
        private readonly RegistrationsRepository regRepo;
        private readonly CarsRepository carRepo;

        public NotificationService()
        {
            regRepo = new RegistrationsRepository();
            carRepo = new CarsRepository();
        }

        public List<RegistrationNotification> GetUpcomingExpirations()
        {
            var result = new List<RegistrationNotification>();
            var cars = carRepo.GetAll();

            foreach (var car in cars)
            {
                var reg = regRepo.GetLatestForCar(car.Id);
                if (reg == null) continue;

                var daysLeft = (reg.ExpirationDate - DateTime.Now.Date).Days;

                if (daysLeft <= 21 && daysLeft >= 0)
                {
                    result.Add(new RegistrationNotification { CarId = car.Id, CarModel = car.Model, DaysRemaining = daysLeft, ExpirationDate = (DateTime)reg.ExpirationDate });
                }
            }

            return result;
        }

        public string GetSummaryMessage()
        {
            var list = GetUpcomingExpirations();
            if (list.Count == 0)
                return "Nema registracija koje uskoro istječu.";

            string msg = "⚠ Registracije koje uskoro istječu:\n\n";

            foreach (var n in list)
            {
                msg += $"{n.CarModel} — istječe za {n.DaysRemaining} dana (datum: {n.ExpirationDate:dd.MM.yyyy})\n";
            }

            return msg;
        }
    }

    public class RegistrationNotification
    {
        public int CarId { get; set; }
        public string CarModel { get; set; }
        public int DaysRemaining { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}
