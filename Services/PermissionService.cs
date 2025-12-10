using CarRentalSystem.Auth;

namespace CarRentalSystem.Services;

public static class PermissionService
{
    public static bool CanManageCars() => CurrentUser.IsAdminOrAbove;

    public static bool CanManageUsers() => CurrentUser.IsSuperAdmin;

    public static bool CanViewReports() => CurrentUser.IsAdminOrAbove;

    public static bool CanManageLocations() => CurrentUser.IsAdminOrAbove;
}
