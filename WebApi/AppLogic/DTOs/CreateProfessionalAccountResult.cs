namespace AppLogic.DTOs;

public enum CreateProfessionalAccountStatus
{
    Created,
    AlreadyExists,
    InvalidData,
}

public sealed record CreateProfessionalAccountResult(CreateProfessionalAccountStatus  Status, CurrentUserDto? User)
{
    public static CreateProfessionalAccountResult Created (CurrentUserDto user) =>
        new(CreateProfessionalAccountStatus.Created, user);

    public static CreateProfessionalAccountResult InvalidData() =>
        new(CreateProfessionalAccountStatus.InvalidData, null);

    public static CreateProfessionalAccountResult AlreadyExists() =>
        new(CreateProfessionalAccountStatus.AlreadyExists, null);
}