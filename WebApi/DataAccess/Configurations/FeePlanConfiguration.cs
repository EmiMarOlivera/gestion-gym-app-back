using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class FeePlanConfiguration : IEntityTypeConfiguration<FeePlan>
    {
        public void Configure(EntityTypeBuilder<FeePlan> b)
        {
            b.Property(x => x.Amount).HasPrecision(12, 2);
            b.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            b.Property(x => x.Period).HasConversion<string>().HasMaxLength(20);

            b.HasOne(x => x.AlumnOrgLink).WithMany(l => l.FeePlans).HasForeignKey(x => x.AlumnOrgLinkId);

            // Una sola cuota activa por vínculo
            b.HasIndex(x => x.AlumnOrgLinkId).IsUnique().HasFilter("[IsActive] = 1");
        }
    }
}
