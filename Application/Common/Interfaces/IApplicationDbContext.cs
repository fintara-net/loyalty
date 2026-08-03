using Microsoft.EntityFrameworkCore;
using Rara.Loyalty.Domain.Entities.Identity;

namespace Rara.Loyalty.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<Branch> Branches { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<Role> Roles { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<UserBranch> UserBranches { get; }
    DbSet<UserRoleAssignment> UserRoleAssignments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
