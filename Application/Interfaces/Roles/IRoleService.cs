namespace Rara.Loyalty.Application.Interfaces.Roles;
using Rara.Loyalty.Infra.Identity;
using Rara.Loyalty.Application.Roles;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);

    Task<RoleDto> CreateRoleAsync(
        CreateRoleRequest request,
        CancellationToken cancellationToken = default
    );

    Task<RoleDto> UpdateRolePermissionAsync(
        Guid id,
        UpdateRolePermissionRequest request,
        CancellationToken cancellationToken = default
    );
    Task<RoleDto> DeleteRoleAsync(Guid id, CancellationToken cancellationToken = default);

    Task AssignRoleToUserAsync(
        Guid userId,
        Guid roleId,
        CancellationToken cancellationToken = default
    );
}
