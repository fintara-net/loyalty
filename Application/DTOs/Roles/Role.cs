namespace Rara.Loyalty.Application.DTOs.Roles;

public record RoleDto(Guid Id, string Name, string? Description, IReadOnlyList<string> Permissions);

public record CreateRoleRequest(string Name, string? Description, List<string> Permissions);

public record UpdateRolePermissionRequest(List<string> Permissions);
