using Domain.Entities;

namespace AppLogic.Interfaces;

public interface IUserAccountRepository
{
    /// <summary>Returns a tracked user linked to the given external identifier (Entra oid), or null.</summary>
    Task<User?> FindByProviderSubjectAsync(string providerSubject, CancellationToken cancellationToken);

    /// <summary>Organization of the user's active staff membership, or null if there is none.</summary>
    Task<Guid?> FindActiveOrganizationIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Persists pending changes. Returns false when a concurrency conflict (RowVersion) occurred.</summary>
    Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken);

    Task<bool> ExistsByOidOrEmailAsync(string providerSubject, string email, CancellationToken cancellationToken);

    void Add(User user);


}
