namespace Rara.Loyalty.Application.Common.Interfaces;

/// <summary>
/// Resolved once per request from the authenticated user's JWT claims.
/// Never populate this from route/query/body values - that would let a user
/// pass a different tenant_id and escape their own tenant's data.
/// </summary>
public interface ITenantContext
{
    Guid? TenantId { get; }
    Guid? BranchId { get; }
    bool IsResolved { get; }
}

public interface ITenantContextSetter
{
    void SetBranch(Guid branchId);
}
