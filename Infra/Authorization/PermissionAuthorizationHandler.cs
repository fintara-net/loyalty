using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Rara.Loyalty.Infra.Persistence;
using Rara.Loyalty.Infra.Services;

namespace Rara.Loyalty.Infra.Authorization;

public sealed class PermissionAuthorizationHandler(
    ApplicationDbContext db,
    TenantContext tenantContext)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (!Guid.TryParse(
                context.User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            return;

        if (tenantContext.TenantId is null || tenantContext.BranchId is null)
            return;

        var allowed = await db.UserRoleAssignments
            .Where(x =>
                x.UserId == userId &&
                x.BranchId == tenantContext.BranchId.Value &&
                x.Branch.TenantId == tenantContext.TenantId.Value)
            .SelectMany(x => x.Role.RolePermissions)
            .AnyAsync(x =>
                x.Permission.Code == requirement.Permission &&
                x.Permission.IsActive);

        if (allowed)
            context.Succeed(requirement);
    }
}
