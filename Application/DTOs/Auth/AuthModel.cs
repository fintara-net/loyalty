namespace Rara.Loyalty.Application.DTOs.Auth;

public record LoginRequest(string Email, string Password, string? TenantSlug = null);

public record RegisterRequest(
    string TenantId,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    Guid? BranchId
);

public record AuthResponse_Old(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    Guid UserId,
    Guid TenantId,
    Guid? BranchId,
    IReadOnlyList<string> Roles
);

public record RefreshRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset ExpiresAt,
    Guid UserId,
    Guid TenantId
);
