using AppLogic.DTOs;

namespace AppLogic.Interfaces;

public interface IGetCurrentUser
{
    Task<GetCurrentUserResult> ExecuteAsync(string providerSubject, CancellationToken cancellationToken);
}
