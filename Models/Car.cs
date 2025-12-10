
namespace CarRentalSystem.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string RegistrationNumber { get; set; }
        public int Year { get; set; }
        public int CurrentMileage { get; set; }
        public int StatusId { get; set; }
        public string FuelType { get; set; }
        public string TransmissionType { get; set; }
        public int Seats { get; set; }
        public int Doors { get; set; }
        public int LocationId { get; set; }
        public string ImageFileName { get; set; }
        public DateTime RegistrationExpiryDate { get; set; }
        public DateTime? InsuranceExpiryDate { get; set; }
        public DateTime? TechnicalInspectionDate { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; }

        
        public int DaysUntilRegistrationExpires => (RegistrationExpiryDate.Date - DateTime.Today).Days;

        public bool RegistrationExpiringSoon => DaysUntilRegistrationExpires <= 21 && DaysUntilRegistrationExpires > 0;
        public bool RegistrationExpired => DaysUntilRegistrationExpires <= 0;

        public string FullDisplayName => $"{Make} {Model} ({RegistrationNumber})";
        public string RegistrationStatusText =>
            RegistrationExpired ? "ISTEKLA!" :
            DaysUntilRegistrationExpires <= 7 ? "HITNO!" :
            DaysUntilRegistrationExpires <= 21 ? "Uskoro ističe" : "U redu";

        public string? LicensePlate { get; internal set; }
        public DateTime RegistrationExpiration { get; internal set; }
        public string Status { get; internal set; }
        public object Brand { get; internal set; }
        public object Mileage { get; internal set; }
        public object ImagePath { get; internal set; }
    }
}