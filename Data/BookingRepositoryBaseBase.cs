using CarRentalSystem.UI.Bookings;
using MySql.Data.MySqlClient;

namespace CarRentalSystem.Data
{
    public class BookingRepositoryBaseBase
    {

        public int Insert(BookingModel b)
        {
            using var conn = DB.GetConnection();

            // izračun cijene
            int days = (b.EndDate.Date - b.StartDate.Date).Days;
            if (days <= 0) days = 1;
            b.TotalPrice = b.DailyRate * days * (1 - b.DiscountPercent / 100m);

            int statusId = GetBookingStatusId("RESERVED", conn);

            string sql = @"
INSERT INTO Bookings
(CarId,CustomerId,PickUpLocationId,DropOffLocationId,BookingStatusId,
 DriverUserId,CreatedByUserId,StartDate,EndDate,PlannedReturnDate,
 DailyRate,TotalPrice,DiscountPercent,Notes)
VALUES
(@car,@cust,@pick,@drop,@status,@driver,@created,@start,@end,@planned,
 @rate,@total,@disc,@notes);
SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@car", b.CarId);
            cmd.Parameters.AddWithValue("@cust", b.CustomerId);
            cmd.Parameters.AddWithValue("@pick", b.PickUpLocationId);
            cmd.Parameters.AddWithValue("@drop", b.DropOffLocationId);
            cmd.Parameters.AddWithValue("@status", statusId);
            cmd.Parameters.AddWithValue("@driver", b.DriverUserId);
            cmd.Parameters.AddWithValue("@created", b.CreatedByUserId);
            cmd.Parameters.AddWithValue("@start", b.StartDate);
            cmd.Parameters.AddWithValue("@end", b.EndDate);
            cmd.Parameters.AddWithValue("@planned", b.PlannedReturnDate);
            cmd.Parameters.AddWithValue("@rate", b.DailyRate);
            cmd.Parameters.AddWithValue("@total", b.TotalPrice);
            cmd.Parameters.AddWithValue("@disc", b.DiscountPercent);
            cmd.Parameters.AddWithValue("@notes", b.Notes);

            int newId = Convert.ToInt32(cmd.ExecuteScalar());
            return newId;
        }
    }
}