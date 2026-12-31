using Domain.Enums;

namespace AppLogic.DTOs;

public sealed record CurrentUserDto(
    Guid UserId,
    UserRole Role,
    string FullName,
    string Email,
    Guid? OrganizationId);
