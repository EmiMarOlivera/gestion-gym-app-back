using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace TrainerApp.DataAccess.Seeding;

/// <summary>Development-only seed. Controlled by Seed:Enabled, Seed:PersonalTrainerOid, Seed:AlumnOid.</summary>
public static class DevelopmentSeeder
{
    public static async Task SeedAsync(AppDbContext db, IConfiguration config, CancellationToken cancellationToken)
    {
        if (!bool.TryParse(config["Seed:Enabled"], out var enabled) || !enabled)
            return;

        var ptOid = config["Seed:PersonalTrainerOid"];
        var alumnOid = config["Seed:AlumnOid"];

        if (!string.IsNullOrWhiteSpace(ptOid)
            && !await db.Users.AnyAsync(u => u.ProviderSubject == ptOid, cancellationToken))
        {
            var pt = new User
            {
                Email = "seed.pt@example.invalid",
                FullName = "Seed Personal Trainer",
                Role = UserRole.PersonalTrainer,
                AuthProvider = AuthProvider.Microsoft,
                ProviderSubject = ptOid,
                IsActive = true
            };
            var org = new Organization
            {
                Name = "Seed Organization",
                UniqueCode = "SEEDORG1",
                Type = OrgType.PtIndependent
            };
            db.Users.Add(pt);
            db.Organizations.Add(org);
            db.StaffMembers.Add(new StaffMember
            {
                User = pt,
                Organization = org,
                OrgRole = OrgRole.Admin,
                IsActive = true,
                JoinedAt = DateTimeOffset.UtcNow
            });
        }

        if (!string.IsNullOrWhiteSpace(alumnOid)
            && !await db.Users.AnyAsync(u => u.ProviderSubject == alumnOid, cancellationToken))
        {
            db.Users.Add(new User
            {
                Email = "seed.alumn@example.invalid",
                FullName = "Seed Alumn",
                Role = UserRole.Alumn,
                AuthProvider = AuthProvider.Microsoft,
                ProviderSubject = alumnOid,
                IsActive = true
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
