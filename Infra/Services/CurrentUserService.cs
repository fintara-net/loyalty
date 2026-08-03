using System.Security.Claims;
using Microsoft.AspNetCore.Http;

using Rara.Loyalty.Application.Common.Interfaces;

namespace Rara.Loyalty.Infra.Services;

public sealed class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal User => accessor.HttpContext?.User ?? new ClaimsPrincipal();

    public Guid? UserId => ParseClaim(ClaimTypes.NameIdentifier);
    public Guid? TenantId => ParseClaim("tenant_id");
    public bool IsAuthenticated => User.Identity?.IsAuthenticated == true;

   // public IReadOnlyList<string> Roles => User.FindFirstValue(ClaimTypes.Role);

    private Guid? ParseClaim(string type)
        => Guid.TryParse(User.FindFirstValue(type), out var id) ? id : null;
}
