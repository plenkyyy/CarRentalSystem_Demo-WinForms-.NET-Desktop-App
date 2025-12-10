using CarRentalSystem.Models;

namespace CarRentalSystem.UI.Bookings
{
    internal class BookingModel : Booking
    {
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int PickUpLocationId { get; set; }
        public int DropOffLocationId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime PlannedReturnDate { get; set; }
        public decimal DailyRate { get; set; }
        public int DiscountPercent { get; set; }
        public object CreatedByUserId { get; set; }
        public string Notes { get; set; }
        public object DriverUserId { get; internal set; }
        public object ActualReturnDate { get; internal set; }
        public string BookingStatusName { get; internal set; }
        public string BookingStatusCode { get; internal set; }
        public string DropOffLocationName { get; internal set; }
        public int BookingStatusId { get; internal set; }
        public string PickUpLocationName { get; internal set; }
        public string CustomerName { get; internal set; }
        public string CarDisplay { get; internal set; }
    }
}