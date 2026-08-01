namespace Rara.Loyalty.Infra.Identity;

using Rara.Loyalty.Domain.Entities.Common;

public class Permission : BaseEntity
{
    public string Name { get; set; } // e.g. "Orders.Create", "Reports.View"
    public string Module { get; set; } = default!;
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class RolePermission
{
    public Guid RoleId { get; set; }

    public ApplicationRole Role { get; set; }

    public Guid PermissionId { get; set; }

    public Permission Permission { get; set; } = default!;
}
