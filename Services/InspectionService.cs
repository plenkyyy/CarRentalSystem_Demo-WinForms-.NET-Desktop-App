using CarRentalSystem.Data;
using CarRentalSystem.Models;
using System.Collections.Generic;

namespace CarRentalSystem.Services
{
    public class InspectionService
    {
        private readonly VehicleInspectionRepository repo;
        private readonly CarsRepository carRepo;

        public InspectionService()
        {
            repo = new VehicleInspectionRepository();
            carRepo = new CarsRepository();
        }

        public List<VehicleInspection> GetAll() => repo.GetAll();

        public List<VehicleInspection> GetInspectionsForCar(int carId)
            => repo.GetByCar(carId);

        public bool CreateInspection(VehicleInspection i, out string error)
        {
            error = "";

            if (i.Odometer < 0)
            {
                error = "Kilometraža ne može biti negativna.";
                return false;
            }

            repo.Insert(i);

            // automatski mijenjamo status vozila
            if (i.InspectionType == "PreRent")
            {
                carRepo.UpdateStatus(i.CarId, "Rented");
            }
            else if (i.InspectionType == "PostRent")
            {
                if (i.TechnicalStatus.Contains("oštećen"))
                    carRepo.UpdateStatus(i.CarId, "Damaged");
                else
                    carRepo.UpdateStatus(i.CarId, "Active");
            }

            return true;
        }

        public string GenerateInspectionSummary(int carId)
        {
            var list = repo.GetByCar(carId);
            if (list.Count == 0) return "Nema pregleda.";

            VehicleInspection last = list[0];

            return
                $"Posljednji pregled vozila:\n" +
                $"- Datum: {last.InspectionDate}\n" +
                $"- Kilometraža: {last.Odometer} km\n" +
                $"- Gorivo: {last.FuelLevel} %\n" +
                $"- Tehničko stanje: {last.TechnicalStatus}\n" +
                $"- Napomena: {last.Notes}";
        }
    }
}
