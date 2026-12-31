using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class AlumnOrgLinkConfiguration : IEntityTypeConfiguration<AlumnOrgLink>
    {
        public void Configure(EntityTypeBuilder<AlumnOrgLink> b)
        {
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.InitiatedBy).HasMaxLength(20).IsRequired();
            b.Property(x => x.UnlinkedBy).HasMaxLength(20);

            b.HasOne(x => x.Alumn).WithMany(a => a.OrgLinks).HasForeignKey(x => x.AlumnId);
            b.HasOne(x => x.Organization).WithMany(o => o.AlumnLinks).HasForeignKey(x => x.OrganizationId);
            b.HasOne(x => x.WaiverConsent).WithMany().HasForeignKey(x => x.WaiverConsentId);

            // Un solo vínculo no desvinculado por alumno y Organización
            b.HasIndex(x => new { x.AlumnId, x.OrganizationId })
                .IsUnique().HasFilter("[Status] <> 'Unlinked'");
        }
    }
}
