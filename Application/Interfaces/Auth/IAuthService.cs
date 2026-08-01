namespace Rara.Loyalty.Application.Interfaces.Auth;
using Rara.Loyalty.Application.Auth;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(
        LoginRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default
    );
    Task<LoginResponse> RegisterAsync(
        RegisterRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default
    );
    Task<LoginResponse> RefreshAsync(
        string refreshToken,
        string? ipAddress,
        CancellationToken cancellationToken = default
    );
}
