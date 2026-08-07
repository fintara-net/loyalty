using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Rara.Loyalty.Infra.Persistence;
using Rara.Loyalty.Infra.Services;

namespace Rara.Loyalty.API.Middleware;

public sealed class BranchContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        ApplicationDbContext db,
        TenantContext tenantContext)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await next(context);
            return;
        }

        if (!Guid.TryParse(
                context.User.FindFirstValue("tenant_id"),
                out var tenantId))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        tenantContext.SetTenant(tenantId);

        var branchHeader = context.Request.Headers["X-Branch-Id"].FirstOrDefault();

        if (!Guid.TryParse(branchHeader, out var branchId))
        {
            await next(context);
            return;
        }

        if (!Guid.TryParse(
                context.User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var valid = await db.UserBranches.AnyAsync(x =>
            x.UserId == userId &&
            x.BranchId == branchId &&
            x.Branch.TenantId == tenantId &&
            x.Branch.IsActive);

        if (!valid)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(
                new { error = "User does not have access to this branch." });
            return;
        }

        tenantContext.SetBranch(branchId);

        await next(context);
    }
}
