using CarRentalSystem.Models;

namespace CarRentalSystem.Auth
{
    public static class CurrentUser
    {
        public static User? User { get; private set; }

        public static void Set(User u) => User = u;

        public static bool IsLoggedIn => User != null;
        public static string Role => User?.Role ?? "Worker";

        public static bool IsSuperAdmin => Role == "SuperAdmin";
        public static bool IsAdminOrAbove => Role == "SuperAdmin" || Role == "Admin";
    }
}
