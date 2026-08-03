using Microsoft.AspNetCore.Identity;

namespace Rara.Loyalty.Infra.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public Guid TenantId { get; set; }
    public string? FullName { get; set; }
    public bool IsActive { get; set; } = true;
}
