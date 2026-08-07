using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rara.Loyalty.Application.DTOs.Auth;
using Rara.Loyalty.Infra.Authentication;
using Rara.Loyalty.Infra.Identity;
using Rara.Loyalty.Infra.Persistence;

namespace Rara.Loyalty.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    ApplicationDbContext db,
    JwtTokenService jwt,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null || !user.IsActive ||
            !await userManager.CheckPasswordAsync(user, request.Password))
            return Unauthorized(new { error = "Invalid credentials." });

        return Ok(await IssueTokens(user));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest request)
    {
        var hash = jwt.HashRefreshToken(request.RefreshToken);

        var stored = await db.RefreshTokens
            .SingleOrDefaultAsync(x => x.TokenHash == hash);

        if (stored is null || !stored.IsActive)
            return Unauthorized(new { error = "Invalid refresh token." });

        stored.RevokedAt = DateTimeOffset.UtcNow;

        var user = await userManager.FindByIdAsync(stored.UserId.ToString());

        if (user is null || !user.IsActive)
            return Unauthorized();

        var response = await IssueTokens(user, stored);
        await db.SaveChangesAsync();

        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterRequest request)
    {
        var tenant = await db.Tenants
            .OrderBy(x => x.Name)
            .FirstOrDefaultAsync();

        if (tenant is null)
            return BadRequest(new { error = "No tenant is available for registration." });

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Created("", new { user.Id, user.Email });
    }

    private async Task<AuthResponse> IssueTokens(
        ApplicationUser user,
        RefreshToken? replaced = null)
    {
        var access = jwt.CreateAccessToken(user);
        var rawRefresh = jwt.CreateRefreshToken();
        var refreshHash = jwt.HashRefreshToken(rawRefresh);

        var entity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = refreshHash,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(
                configuration.GetValue("Jwt:RefreshTokenDays", 30))
        };

        db.RefreshTokens.Add(entity);

        if (replaced is not null)
            replaced.ReplacedByTokenHash = refreshHash;

        await db.SaveChangesAsync();

        return new AuthResponse(
            
            access.Token,
            rawRefresh,
            access.ExpiresAt,
            user.Id,
            user.TenantId
            );
    }
}
