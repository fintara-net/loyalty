namespace Rara.Loyalty.Application.Auth;

public record LoginRequest(string Email, string Password, string? TenantSlug = null);

public record RegisterRequest(
    string TenantId,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    Guid? BranchId
);

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    Guid UserId,
    Guid TenantId,
    Guid? BranchId,
    IReadOnlyList<string> Roles
);
