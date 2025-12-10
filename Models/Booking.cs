namespace CarRentalSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal DailyRate { get; set; }
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } // Pending, Confirmed, Completed, Cancelled
    }
}
