namespace Rara.Loyalty.Domain.Entities.Identity;

public class UserRoleAssignment
{
    public Guid UserId { get; set; }
    public Guid BranchId { get; set; }
    public Guid RoleId { get; set; }

    public Branch Branch { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
