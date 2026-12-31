namespace AppLogic.DTOs;

public enum GetCurrentUserStatus
{
    Success,
    NotFound,
    AccountDisabled
}

public sealed record GetCurrentUserResult(GetCurrentUserStatus Status, Guid? UserId, CurrentUserDto? User)
{
    public static GetCurrentUserResult Found(CurrentUserDto user) =>
        new(GetCurrentUserStatus.Success, user.UserId, user);

    public static GetCurrentUserResult NotFound() =>
        new(GetCurrentUserStatus.NotFound, null, null);

    public static GetCurrentUserResult Disabled(Guid userId) =>
        new(GetCurrentUserStatus.AccountDisabled, userId, null);
}
