using CarRentalSystem.Models;
using CarRentalSystem.UI.Bookings;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace CarRentalSystem.Data
{
    public class BookingRepositoryBase : BookingRepositoryBaseBase
    {
    }

    public class BookingRepository : BookingRepositoryBase
    {
        // helper za status ID po kodu
        private int GetBookingStatusId(string code, MySqlConnection conn)
        {
            using var cmd = new MySqlCommand(
                "SELECT Id FROM BookingStatus WHERE Code = @c LIMIT 1", conn);
            cmd.Parameters.AddWithValue("@c", code);
            var o = cmd.ExecuteScalar();
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public DataTable GetBookings(string search, string statusCode, DateTime from, DateTime to)
        {
            using var conn = DB.GetConnection();

            string sql = @"
SELECT
    b.Id,
    CONCAT(c.Make, ' ', c.Model, ' (', c.RegistrationNumber, ')') AS Car,
    CONCAT(cu.FirstName, ' ', cu.LastName) AS Customer,
    bs.Name AS Status,
    b.StartDate,
    b.EndDate,
    b.TotalPrice
FROM Bookings b
JOIN Cars c        ON b.CarId = c.Id
JOIN Customers cu  ON b.CustomerId = cu.Id
JOIN BookingStatus bs ON b.BookingStatusId = bs.Id
WHERE DATE(b.StartDate) BETWEEN @from AND @to
";

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += @" AND (
                    cu.FirstName LIKE @s OR
                    cu.LastName LIKE @s OR
                    c.RegistrationNumber LIKE @s OR
                    c.Model LIKE @s
                )";
            }

            if (!string.IsNullOrWhiteSpace(statusCode) && statusCode != "All")
            {
                sql += " AND bs.Code = @statusCode";
            }

            sql += " ORDER BY b.StartDate DESC";

            using var da = new MySqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@from", from.Date);
            da.SelectCommand.Parameters.AddWithValue("@to", to.Date);
            da.SelectCommand.Parameters.AddWithValue("@s", "%" + (search ?? "") + "%");
            da.SelectCommand.Parameters.AddWithValue("@statusCode", statusCode);

            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool IsCarAvailable(int carId, DateTime start, DateTime end, int? excludeBookingId = null)
        {
            using var conn = DB.GetConnection();
            string sql = @"
SELECT COUNT(*) FROM Bookings b
JOIN BookingStatus bs ON b.BookingStatusId = bs.Id
WHERE b.CarId = @carId
  AND bs.Code IN ('RESERVED','IN_PROGRESS')
  AND NOT (@end <= b.StartDate OR @start >= b.EndDate)
";

            if (excludeBookingId.HasValue)
                sql += " AND b.Id <> @excludeId";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@carId", carId);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
            cmd.Parameters.AddWithValue("@excludeId", excludeBookingId);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count == 0;
        }

        public void UpdateStatus(int bookingId, string newStatusCode)
        {
            using var conn = DB.GetConnection();
            int statusId = GetBookingStatusId(newStatusCode, conn);

            using var cmd = new MySqlCommand(
                "UPDATE Bookings SET BookingStatusId=@s WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", bookingId);
            cmd.Parameters.AddWithValue("@s", statusId);
            cmd.ExecuteNonQuery();
        }

        public void SetActualReturnDate(int bookingId, DateTime returnDate)
        {
            using var conn = DB.GetConnection();
            using var cmd = new MySqlCommand(
                "UPDATE Bookings SET ActualReturnDate=@d WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", bookingId);
            cmd.Parameters.AddWithValue("@d", returnDate);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int bookingId)
        {
            using var conn = DB.GetConnection();
            using var cmd = new MySqlCommand("DELETE FROM Bookings WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", bookingId);
            cmd.ExecuteNonQuery();
        }

        internal IEnumerable<object> GetAll()
        {
            throw new NotImplementedException();
        }

        internal Booking GetById(int id)
        {
            throw new NotImplementedException();
        }

        internal void Update(Booking b)
        {
            throw new NotImplementedException();
        }

        internal object GetBookings(object text1, object text2, object value1, object value2)
        {
            throw new NotImplementedException();
        }
    }
}
