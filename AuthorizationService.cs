namespace SafeVault.Services;

public class AuthorizationService
{
    public bool HasAccess(string? userRole, string requiredRole)
    {
        if (string.IsNullOrWhiteSpace(userRole) || string.IsNullOrWhiteSpace(requiredRole))
        {
            return false;
        }

        return userRole.Equals(requiredRole, StringComparison.OrdinalIgnoreCase);
    }

    public bool CanAccessAdminDashboard(string? userRole)
    {
        return HasAccess(userRole, "admin");
    }
}
