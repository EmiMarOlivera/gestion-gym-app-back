using AppLogic.DTOs;
using AppLogic.Interfaces;
using AppLogic.UseCases;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Time.Testing;

namespace Tests.Unit;

public class GetCurrentUserUseCaseTests
{
    private sealed class FakeRepository(User? user, Guid? organizationId) : IUserAccountRepository
    {
        public int SaveCalls { get; private set; }

        public Task<User?> FindByProviderSubjectAsync(string providerSubject, CancellationToken cancellationToken) =>
            Task.FromResult(user);

        public Task<Guid?> FindActiveOrganizationIdAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(organizationId);

        public Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveCalls++;
            return Task.FromResult(true);
        }

        public Task<bool> ExistsByOidOrEmailAsync(string providerSubject, string email, CancellationToken cancellationToken) =>
    Task.FromResult(false);

public void Add(User user) { }
    }

    private static User NewUser(UserRole role, bool active = true) => new()
    {
        Email = "a@b.c",
        FullName = "Some Name",
        Role = role,
        ProviderSubject = "oid-1",
        IsActive = active
    };

    [Fact]
    public async Task PersonalTrainer_with_organization_returns_organization()
    {
        var orgId = Guid.NewGuid();
        var repo = new FakeRepository(NewUser(UserRole.PersonalTrainer), orgId);
        var clock = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var result = await new GetCurrentUserUseCase(repo, clock).ExecuteAsync("oid-1", CancellationToken.None);

        Assert.Equal(GetCurrentUserStatus.Success, result.Status);
        Assert.Equal(orgId, result.User!.OrganizationId);
        Assert.Equal(1, repo.SaveCalls);
    }

    [Fact]
    public async Task PersonalTrainer_without_organization_returns_null_organization()
    {
        var repo = new FakeRepository(NewUser(UserRole.PersonalTrainer), null);

        var result = await new GetCurrentUserUseCase(repo, TimeProvider.System).ExecuteAsync("oid-1", CancellationToken.None);

        Assert.Equal(GetCurrentUserStatus.Success, result.Status);
        Assert.Null(result.User!.OrganizationId);
    }

    [Fact]
    public async Task Alumn_always_has_null_organization_and_login_is_recorded()
    {
        var user = NewUser(UserRole.Alumn);
        var repo = new FakeRepository(user, Guid.NewGuid());
        var now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var result = await new GetCurrentUserUseCase(repo, new FakeTimeProvider(now)).ExecuteAsync("oid-1", CancellationToken.None);

        Assert.Null(result.User!.OrganizationId);
        Assert.Equal(now, user.LastLoginAt);
    }

    [Fact]
    public async Task Disabled_user_is_reported_and_not_updated()
    {
        var repo = new FakeRepository(NewUser(UserRole.Alumn, active: false), null);

        var result = await new GetCurrentUserUseCase(repo, TimeProvider.System).ExecuteAsync("oid-1", CancellationToken.None);

        Assert.Equal(GetCurrentUserStatus.AccountDisabled, result.Status);
        Assert.Equal(0, repo.SaveCalls);
    }

    [Fact]
    public async Task Unknown_user_returns_not_found()
    {
        var repo = new FakeRepository(null, null);

        var result = await new GetCurrentUserUseCase(repo, TimeProvider.System).ExecuteAsync("oid-x", CancellationToken.None);

        Assert.Equal(GetCurrentUserStatus.NotFound, result.Status);
    }
}
