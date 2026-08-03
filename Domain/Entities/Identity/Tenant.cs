namespace Rara.Loyalty.Domain.Entities.Identity;

using Rara.Loyalty.Domain.Entities.Common;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ContactPersonName { get; set; }
    public string ContactPersonMobile { get; set; }
    public string ContactPersonEmail { get; set; }

    public string Code { get; set; }

    public string? LogoUrl { get; set; }

    public int PermissionVersion { get; set; } = 1;
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
    public ICollection<Role> Roles { get; set; }
}
