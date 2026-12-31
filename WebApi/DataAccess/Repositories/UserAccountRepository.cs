using AppLogic.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TrainerApp.DataAccess.Repositories;

public sealed class UserAccountRepository(AppDbContext db) : IUserAccountRepository
{
    public Task<User?> FindByProviderSubjectAsync(string providerSubject, CancellationToken cancellationToken) =>
        db.Users.FirstOrDefaultAsync(u => u.ProviderSubject == providerSubject, cancellationToken);

    public async Task<Guid?> FindActiveOrganizationIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var organizationId = await db.StaffMembers
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.IsActive)
            .OrderBy(s => s.JoinedAt)
            .Select(s => (Guid?)s.OrganizationId)
            .FirstOrDefaultAsync(cancellationToken);

        return organizationId;
    }

    public async Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }
    public Task<bool> ExistsByOidOrEmailAsync(string providerSubject, string email, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(u => u.ProviderSubject == providerSubject || u.Email == email, cancellationToken);

    public void Add(User user) => db.Users.Add(user);
}
