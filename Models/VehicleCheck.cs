namespace CarRentalSystem.Models
{
    public class VehicleCheck
    {
        public int Id { get; set; }
        public int InspectionId { get; set; }

        public bool TiresOk { get; set; }
        public bool LightsOk { get; set; }
        public bool BodyOk { get; set; }
        public bool InteriorOk { get; set; }
        public bool DocumentsOk { get; set; }
    }
}
