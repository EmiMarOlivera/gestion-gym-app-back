using AppLogic.DTOs;
using AppLogic.Interfaces;
using AppLogic.UseCases;
using Domain.Entities;
using Domain.Enums;

namespace Tests.Unit;

public class CreateProfessionalAccountUseCaseTests
{
    // Falso: "exists" decide qué responde ExistsByOidOrEmailAsync.
    // Guarda el usuario que le pasan a Add y cuenta los guardados.
    private sealed class FakeRepository(bool exists) : IUserAccountRepository
    {
        public User? AddedUser { get; private set; }
        public int SaveCalls { get; private set; }

        public Task<bool> ExistsByOidOrEmailAsync(string providerSubject, string email, CancellationToken cancellationToken) =>
            Task.FromResult(exists);

        public void Add(User user) => AddedUser = user;

        public Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveCalls++;
            return Task.FromResult(true);
        }

        // CU3 no los usa, pero la interfaz los exige
        public Task<User?> FindByProviderSubjectAsync(string providerSubject, CancellationToken cancellationToken) =>
            Task.FromResult<User?>(null);

        public Task<Guid?> FindActiveOrganizationIdAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult<Guid?>(null);
    }

    private static readonly CreateProfessionalAccountRequest ValidRequest = new("099 123 456", "Emiliano Olivera");

    [Fact]
    public async Task Valid_data_and_new_user_creates_personal_trainer()
    {
        var repo = new FakeRepository(exists: false);

        var result = await new CreateProfessionalAccountUseCase(repo)
            .ExecuteAsync(ValidRequest, "oid-1", "pt@test.com", CancellationToken.None);

        Assert.Equal(CreateProfessionalAccountStatus.Created, result.Status);
        Assert.Equal(UserRole.PersonalTrainer, repo.AddedUser!.Role);
        Assert.Equal("oid-1", repo.AddedUser.ProviderSubject);
        Assert.Equal("pt@test.com", repo.AddedUser.Email);
        Assert.Equal(1, repo.SaveCalls);
        Assert.Null(result.User!.OrganizationId);
    }

    [Fact]
    public async Task Invalid_phone_returns_invalid_data_and_saves_nothing()
    {
        var repo = new FakeRepository(exists: false);
        var request = new CreateProfessionalAccountRequest("099abc", "Emiliano Olivera");

        var result = await new CreateProfessionalAccountUseCase(repo)
            .ExecuteAsync(request, "oid-1", "pt@test.com", CancellationToken.None);

        Assert.Equal(CreateProfessionalAccountStatus.InvalidData, result.Status);
        Assert.Equal(0, repo.SaveCalls);
    }

    [Fact]
    public async Task Short_name_returns_invalid_data()
    {
        var repo = new FakeRepository(exists: false);
        var request = new CreateProfessionalAccountRequest("099 123 456", " E ");

        var result = await new CreateProfessionalAccountUseCase(repo)
            .ExecuteAsync(request, "oid-1", "pt@test.com", CancellationToken.None);

        Assert.Equal(CreateProfessionalAccountStatus.InvalidData, result.Status);
    }

    [Fact]
    public async Task Existing_oid_or_email_returns_already_exists_and_saves_nothing()
    {
        var repo = new FakeRepository(exists: true);

        var result = await new CreateProfessionalAccountUseCase(repo)
            .ExecuteAsync(ValidRequest, "oid-1", "pt@test.com", CancellationToken.None);

        Assert.Equal(CreateProfessionalAccountStatus.AlreadyExists, result.Status);
        Assert.Null(repo.AddedUser);
        Assert.Equal(0, repo.SaveCalls);
    }
}