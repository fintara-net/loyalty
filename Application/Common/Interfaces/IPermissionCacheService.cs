namespace Rara.Loyalty.Application.Common.Interfaces;

/// <summary>
/// Resolves the flattened set of permission names for a user's roles.
/// Cache key includes the tenant's PermissionVersion, so bumping that version
/// (done whenever a role's permissions are edited) makes old cache entries
/// simply age out - no manual purge needed across nodes.
/// </summary>
///
///
/*
public interface IPermissionCacheService
{
    Task<HashSet<string>> GetPermissionsForRolesAsync(
        Guid tenantId,
        IEnumerable<string> roleNames,
        int permissionVersion,
        CancellationToken cancellationToken = default
    );

    Task InvalidateTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

*/
