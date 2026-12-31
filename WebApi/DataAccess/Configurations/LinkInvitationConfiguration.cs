using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class LinkInvitationConfiguration : IEntityTypeConfiguration<LinkInvitation>
    {
        public void Configure(EntityTypeBuilder<LinkInvitation> b)
        {
            b.Property(x => x.Kind).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.TargetEmail).HasMaxLength(256).IsRequired();
            b.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();

            b.HasOne(x => x.Organization).WithMany(o => o.Invitations)
                .HasForeignKey(x => x.OrganizationId);
            b.HasOne(x => x.Alumn).WithMany(a => a.Invitations)
                .HasForeignKey(x => x.AlumnId).IsRequired(false);
            b.HasOne(x => x.SupersededBy).WithMany()
                .HasForeignKey(x => x.SupersededById).IsRequired(false);

            b.HasIndex(x => x.TokenHash).IsUnique();
            b.HasIndex(x => new { x.TargetEmail, x.Status });
        }
    }
}
