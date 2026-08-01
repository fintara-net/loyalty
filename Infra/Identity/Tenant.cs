namespace Rara.Loyalty.Infra.Identity;
using Rara.Loyalty.Domain.Entities.Common;

public class Tenant : BaseEntity
{
    public string Name { get; set; }
    public string ContactPersonName { get; set; }
    public string ContactPersonMobile { get; set; }
    public string ContactPersonEmail { get; set; }

    public string? LogoUrl { get; set; }

    public int PermissionVersion { get; set; } = 1;
    public ICollection<Branch> Branches { get; set; }
    public ICollection<ApplicationRole> Roles { get; set; }
}
