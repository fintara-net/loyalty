using Microsoft.AspNetCore.Identity;

namespace Rara.Loyalty.Infra.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    public Guid? TenantId { get; set; }
    public string? Description { get; set; }

    public Tenant? Tenant { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
