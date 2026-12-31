using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class RoutineConfiguration : IEntityTypeConfiguration<Routine>
    {
        public void Configure(EntityTypeBuilder<Routine> b)
        {
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            b.HasOne(x => x.Organization).WithMany(o => o.Routines).HasForeignKey(x => x.OrganizationId);
            b.HasOne(x => x.AlumnOrgLink).WithMany(l => l.Routines).HasForeignKey(x => x.AlumnOrgLinkId);
            b.HasOne(x => x.CreatedByStaff).WithMany(s => s.CreatedRoutines).HasForeignKey(x => x.CreatedByStaffId);

            b.HasIndex(x => new { x.AlumnOrgLinkId, x.Status });
        }
    }
}
