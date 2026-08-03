using Rara.Loyalty.Application.Common.Interfaces;

namespace Rara.Loyalty.Infra.Services;

public sealed class TenantContext : ITenantContext, ITenantContextSetter
{
    public Guid? TenantId { get; private set; }
    public Guid? BranchId { get; private set; }
    public bool IsResolved { get; private set; }

    public void SetTenant(Guid tenantId) => TenantId = tenantId;

    public void SetBranch(Guid branchId) => BranchId = branchId;

    public void SetIsResolved(bool isResolved) => IsResolved = isResolved;
}
