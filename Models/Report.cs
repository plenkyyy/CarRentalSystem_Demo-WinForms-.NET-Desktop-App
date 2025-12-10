namespace CarRentalSystem.Models
{
    public class Report
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }

        public string ReportType { get; set; } // Vehicles, Earnings, Rentals, Inspections

        public string FilePath { get; set; }
    }
}
