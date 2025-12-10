namespace CarRentalSystem.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public int? CarId { get; set; }
        public int? UserId { get; set; }

        public string Message { get; set; }
        public string Type { get; set; } // Registration, Damage, Booking, System

        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
