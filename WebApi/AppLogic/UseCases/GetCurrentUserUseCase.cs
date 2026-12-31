using AppLogic.DTOs;
using AppLogic.Interfaces;
using Domain.Enums;

namespace AppLogic.UseCases;

public sealed class GetCurrentUserUseCase(IUserAccountRepository users, TimeProvider clock) : IGetCurrentUser
{
    public async Task<GetCurrentUserResult> ExecuteAsync(string providerSubject, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(providerSubject))
            return GetCurrentUserResult.NotFound();

        var user = await users.FindByProviderSubjectAsync(providerSubject, cancellationToken);
        if (user is null)
            return GetCurrentUserResult.NotFound();

        if (!user.IsActive)
            return GetCurrentUserResult.Disabled(user.Id);

        Guid? organizationId = user.Role == UserRole.PersonalTrainer
            ? await users.FindActiveOrganizationIdAsync(user.Id, cancellationToken)
            : null;

        // Last login is informational: a concurrent update must not fail the request.
        user.LastLoginAt = clock.GetUtcNow();
        await users.TrySaveChangesAsync(cancellationToken);

        return GetCurrentUserResult.Found(
            new CurrentUserDto(user.Id, user.Role, user.FullName, user.Email, organizationId));
    }
}
