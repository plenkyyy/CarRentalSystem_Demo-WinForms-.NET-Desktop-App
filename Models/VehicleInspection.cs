namespace CarRentalSystem.Models
{
    public class VehicleInspection
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int EmployeeId { get; set; }

        public DateTime InspectionDate { get; set; }
        public string ConditionNotes { get; set; }

        public bool IsBeforeRental { get; set; }
        public bool IsApproved { get; set; }
        public int BookingId { get; internal set; }
        public string InspectionType { get; internal set; }
        public int Odometer { get; internal set; }
        public decimal FuelLevel { get; internal set; }
        public string InteriorCleanliness { get; internal set; }
        public string ExteriorCondition { get; internal set; }
        public string TechnicalStatus { get; internal set; }
        public string Notes { get; internal set; }
    }
}
