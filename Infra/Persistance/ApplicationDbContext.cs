namespace Rara.Loyalty.Infra.Persistence;

using Rara.Loyalty.Infra.Identity;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid, IApplicationDbContext>
{
    private readonly ITenantContext? _tenantContext;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantContext tenantContext
    )
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global soft-delete + tenant isolation filters. These close over `this` (the
        // properties above), so they're re-evaluated per-query against whatever tenant
        // the current scoped ITenantContext resolved to - not baked in at model-build time.
        builder
            .Entity<Branch>()
            .HasQueryFilter(
                b => !b.IsDeleted && (!TenantResolved || b.TenantId == CurrentTenantId)
            );

        builder
            .Entity<ApplicationUser>()
            .HasQueryFilter(u => !TenantResolved || u.TenantId == CurrentTenantId);

        builder
            .Entity<ApplicationRole>()
            .HasQueryFilter(
                r => !TenantResolved || r.TenantId == null || r.TenantId == CurrentTenantId
            );
    }
}
