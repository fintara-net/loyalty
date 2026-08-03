namespace Rara.Loyalty.Domain.Entities.Identity;

public class UserBranch
{
    public Guid UserId { get; set; }
    public Guid BranchId { get; set; }

    public Branch Branch { get; set; } = null!;
}
