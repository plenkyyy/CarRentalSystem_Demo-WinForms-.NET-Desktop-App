namespace CarRentalSystem.Data
{
    public class Registration
    {
        public object CarId { get; internal set; }
        public object RegistrationDate { get; internal set; }
        public object ExpirationDate { get; internal set; }
        public object InsuranceNumber { get; internal set; }
        public object Cost { get; internal set; }
        public object Comment { get; internal set; }
        public int Id { get; internal set; }
    }
}