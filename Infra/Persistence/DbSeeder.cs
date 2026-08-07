using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rara.Loyalty.Domain.Entities.Common;
using Rara.Loyalty.Domain.Entities.Identity;
using Rara.Loyalty.Infra.Identity;

namespace Rara.Loyalty.Infra.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        await db.Database.MigrateAsync();

        if (await db.Tenants.AnyAsync())
            return;

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "SUPER",
            ContactPersonName = "SUPER",
            ContactPersonMobile = "1234567890",
            ContactPersonEmail = "admin@fintara.net",
            Code = "SUPER"
        };

        var branch = new Branch
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "Head Office",
            Code = "HQ",
            Address = "Default"
        };

        db.Tenants.Add(tenant);
        db.Branches.Add(branch);

        var permissionCodes = new[]
        {
            "tenant.view",
            "tenant.create",
            "branch.view",
            "branch.create",
            "branch.update",
            "user.view",
            "user.create",
            "user.update",
            "role.view",
            "role.create",
            "role.update",
            "customer.view",
            "customer.create",
            "customer.update",
            "customer.delete",
            "transaction.view",
            "transaction.create",
            "transaction.approve"
        };

        var permissions = permissionCodes
            .Select(
                code =>
                    new Permission
                    {
                        Id = Guid.NewGuid(),
                        Code = code,
                        Name = code,
                        Module = code.Split('.')[0]
                    }
            )
            .ToList();

        db.Permissions.AddRange(permissions);

        var role = new Role
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "Tenant Admin",
            Code = "TENANT_ADMIN",
            IsSystemRole = true
        };

        db.Roles.Add(role);

        db.RolePermissions.AddRange(
            permissions.Select(p => new RolePermission { RoleId = role.Id, PermissionId = p.Id })
        );

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            UserName = "admin@example.com",
            Email = "admin@example.com",
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "Administrator"
        };

        var result = await users.CreateAsync(user, "Admin@12345");
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(x => x.Description))
            );

        db.UserBranches.Add(new UserBranch { UserId = user.Id, BranchId = branch.Id });

        db.UserRoleAssignments.Add(
            new UserRoleAssignment
            {
                UserId = user.Id,
                BranchId = branch.Id,
                RoleId = role.Id
            }
        );

        await db.SaveChangesAsync();
    }
}
