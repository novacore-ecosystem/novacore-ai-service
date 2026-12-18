using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.AI.API.Security;

/// <summary>
/// Checks a permission inside an endpoint that is not served under the back office path
/// </summary>
public static class PermissionGuard
{
    /// <summary>
    /// Throws when the caller lacks a permission
    /// </summary>
    /// <param name="user">Current user</param>
    /// <param name="permission">Permission key</param>
    public static void Ensure(
        ICurrentUserService user,
        string permission)
    {
        var hasPermission = user.GetPermissions().Contains(permission);
        if (!hasPermission)
            throw new ForbiddenException($"Permission '{permission}' is required.");
    }
}
