using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TrainerApp.DataAccess;

namespace Tests.Integration;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string PtOid = "oid-pt";
    public const string AlumnOid = "oid-alumn";
    public static readonly Guid OrganizationId = Guid.NewGuid();
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=unused;Database=unused");
        builder.ConfigureServices(services =>
        {
            var toRemove = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                || d.ServiceType == typeof(DbContextOptions)
                || (d.ServiceType.IsGenericType
                    && d.ServiceType.GetGenericArguments().Contains(typeof(AppDbContext))
                    && d.ServiceType.Name.StartsWith("IDbContextOptionsConfiguration")))
                .ToList();
            foreach (var d in toRemove) services.Remove(d);

            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(_dbName));

            services.AddAuthentication()
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
            services.PostConfigure<AuthenticationOptions>(o =>
            {
                o.DefaultScheme = TestAuthHandler.SchemeName;
                o.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                o.DefaultChallengeScheme = TestAuthHandler.SchemeName;
            });
        });
    }

    public void Seed()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (db.Users.Any()) return;

        var pt = new User { Email = "pt@x.test", FullName = "PT", Role = UserRole.PersonalTrainer, ProviderSubject = PtOid };
        var alumn = new User { Email = "al@x.test", FullName = "Alumn", Role = UserRole.Alumn, ProviderSubject = AlumnOid };
        var org = new Organization { Id = OrganizationId, Name = "Org", UniqueCode = "ORG1" };
        db.Users.AddRange(pt, alumn);
        db.Organizations.Add(org);
        db.StaffMembers.Add(new StaffMember { User = pt, Organization = org, IsActive = true, JoinedAt = DateTimeOffset.UtcNow });
        db.SaveChanges();
    }
}
