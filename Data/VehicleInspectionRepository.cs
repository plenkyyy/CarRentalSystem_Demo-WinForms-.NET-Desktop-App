using CarRentalSystem.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;

namespace CarRentalSystem.Data
{
    public class VehicleInspectionRepository : BaseRepository
    {
        public List<VehicleInspection> GetAll()
        {
            var list = new List<VehicleInspection>();

            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM vehicle_inspections ORDER BY inspectionDate DESC");

            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));

            return list;
        }

        public List<VehicleInspection> GetByCar(int carId)
        {
            var list = new List<VehicleInspection>();

            using var conn = GetConnection();
            var cmd = CreateCommand(conn, "SELECT * FROM vehicle_inspections WHERE carId=@c ORDER BY inspectionDate DESC");
            cmd.Parameters.AddWithValue("@c", carId);

            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));

            return list;
        }

        public void Insert(VehicleInspection i)
        {
            using var conn = GetConnection();
            var cmd = CreateCommand(conn,
                @"INSERT INTO vehicle_inspections
                  (carId,bookingId,employeeId,inspectionType,odometer,fuelLevel,
                   interiorCleanliness,exteriorCondition,technicalStatus,notes)
                  VALUES(@car,@b,@emp,@type,@odo,@fuel,@int,@ext,@tech,@notes)");

            cmd.Parameters.AddWithValue("@car", i.CarId);
            cmd.Parameters.AddWithValue("@b", i.BookingId);
            cmd.Parameters.AddWithValue("@emp", i.EmployeeId);
            cmd.Parameters.AddWithValue("@type", i.InspectionType);
            cmd.Parameters.AddWithValue("@odo", i.Odometer);
            cmd.Parameters.AddWithValue("@fuel", i.FuelLevel);
            cmd.Parameters.AddWithValue("@int", i.InteriorCleanliness);
            cmd.Parameters.AddWithValue("@ext", i.ExteriorCondition);
            cmd.Parameters.AddWithValue("@tech", i.TechnicalStatus);
            cmd.Parameters.AddWithValue("@notes", i.Notes);

            cmd.ExecuteNonQuery();
        }

        private VehicleInspection Map(MySqlDataReader r)
        {
            return new VehicleInspection
            {
                Id = r.GetInt32("id"),
                CarId = r.GetInt32("carId"),
                BookingId = r.IsDBNull("bookingId") ? 0 : r.GetInt32("bookingId"),
                EmployeeId = r.GetInt32("employeeId"),
                InspectionType = r.GetString("inspectionType"),
                InspectionDate = r.GetDateTime("inspectionDate"),
                Odometer = r.GetInt32("odometer"),
                FuelLevel = r.GetDecimal("fuelLevel"),
                InteriorCleanliness = r.GetString("interiorCleanliness"),
                ExteriorCondition = r.GetString("exteriorCondition"),
                TechnicalStatus = r.GetString("technicalStatus"),
                Notes = r.GetString("notes")
            };
        }
    }
}
