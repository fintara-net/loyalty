namespace Rara.Loyalty.Application.Common.Interfaces;

public interface ICurrentUser
{
    Guid? UserId { get; }
    Guid? TenantId { get; }
    bool IsAuthenticated { get; }
    //  IReadOnlyList<string> Roles { get; }
}
