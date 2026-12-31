using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class ConsentRecordConfiguration : IEntityTypeConfiguration<ConsentRecord>
    {
        public void Configure(EntityTypeBuilder<ConsentRecord> b)
        {
            b.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.TextVersion).HasMaxLength(50).IsRequired();

            b.HasOne(x => x.Alumn).WithMany(a => a.Consents).HasForeignKey(x => x.AlumnId);
            b.HasOne(x => x.Organization).WithMany(o => o.Consents)
                .HasForeignKey(x => x.OrganizationId).IsRequired(false);

            b.HasIndex(x => new { x.AlumnId, x.Type, x.OrganizationId });
        }
    }
}
