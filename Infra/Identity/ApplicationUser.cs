using Microsoft.AspNetCore.Identity;

namespace Rara.Loyalty.Infra.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public Guid TenantId { get; set; }
    public Guid? BranchId { get; set; }

    public Tenant Tenant { get; set; }
    public Branch Branch { get; set; }
}
