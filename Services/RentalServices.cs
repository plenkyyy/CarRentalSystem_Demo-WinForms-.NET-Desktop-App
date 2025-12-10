using CarRentalSystem.Data;
using CarRentalSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CarRentalSystem.Services
{
    public class RentalService
    {
        private readonly BookingRepository bookingRepo;
        private readonly CarsRepository carRepo;
        private object b;

        public RentalService()
        {
            bookingRepo = new BookingRepository();
            carRepo = new CarsRepository();
        }

        public List<Booking> GetAll() => (List<Booking>)bookingRepo.GetAll();

        public Booking GetById(int id) => bookingRepo.GetById(id);

        public bool CreateBooking(Booking b, out string error)
        {
            error = "";

            if (b.StartDate >= b.EndDate)
            {
                error = "Datum početka mora biti prije datuma završetka.";
                return false;
            }

            var bookings = bookingRepo.GetAll();
            bool overlaps = bookings.Any(x =>
                b.CarId == b.CarId &&
                b.Status != "Cancelled" &&
                !(b.EndDate <= b.StartDate || b.StartDate >= b.EndDate));

            if (overlaps)
            {
                error = "Vozilo je već rezervirano u tom periodu.";
                return false;
            }

            var car = carRepo.GetById(b.CarId);
            if (car == null)
            {
                error = "Vozilo ne postoji.";
                return false;
            }

            if (car.Status == "Damaged" || car.Status == "InService")
            {
                error = "Ovo vozilo trenutno nije spremno za najam.";
                return false;
            }

            // automatski izračun cijene
            int days = (b.EndDate - b.StartDate).Days;
            b.TotalPrice = b.DailyRate * days;
            b.Status = "Pending";

            bookingRepo.Insert(b);
            return true;
        }

        public bool ConfirmBooking(int bookingId, User employee, out string error)
        {
            error = "";
            var b = bookingRepo.GetById(bookingId);
            if (b == null)
            {
                error = "Rezervacija ne postoji.";
                return false;
            }

            b.Status = "Confirmed";
            b.EmployeeId = employee.Id;

            bookingRepoUpdate(b);
            carRepo.UpdateStatus(b.CarId, "Rented");

            return true;
        }

        private void bookingRepoUpdate(Booking b)
        {
            throw new NotImplementedException();
        }

        public bool CompleteBooking(int bookingId, out string error)
        {
            error = "";
            var b = bookingRepo.GetById(bookingId);
            if (b == null)
            {
                error = "Rezervacija ne postoji.";
                return false;
            }

            b.Status = "Completed";
            bookingRepo.Update(b);

            carRepo.UpdateStatus(b.CarId, "Active");
            return true;
        }

        public bool CancelBooking(int bookingId, out string error)
        {
            error = "";
            var b = bookingRepo.GetById(bookingId);
            if (b == null)
            {
                error = "Rezervacija ne postoji.";
                return false;
            }

            b.Status = "Cancelled";
            bookingRepo.Update(b);

            return true;
        }

        public List<Booking> GetBookingsForCar(int carId)
            => bookingRepo.GetAll().Where(b => b.CarId == carId).ToList();

        public List<Booking> GetBookingsForCustomer(int custId)
            => bookingRepo.GetAll().Where(b => b.CustomerId == custId).ToList();

        public decimal GetRevenue(DateTime from, DateTime to)
        {
            return bookingRepo.GetAll()
                .Where(b => b.Status == "Completed" && b.EndDate >= from && b.EndDate <= to)
                .Sum(b => b.TotalPrice);
        }
    }
}
