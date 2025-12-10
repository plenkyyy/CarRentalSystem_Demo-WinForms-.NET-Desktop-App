namespace CarRentalSystem.Models
{
    public class Permission
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string Name { get; set; }
        public bool Allowed { get; set; }
    }
}
