using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class SchedulePatternConfiguration : IEntityTypeConfiguration<SchedulePattern>
    {
        public void Configure(EntityTypeBuilder<SchedulePattern> b)
        {
            // DaysOfWeek ([Flags]) queda como int en la base

            b.HasOne(x => x.AlumnOrgLink).WithMany(l => l.SchedulePatterns).HasForeignKey(x => x.AlumnOrgLinkId);
            b.HasOne(x => x.StaffMember).WithMany(s => s.SchedulePatterns).HasForeignKey(x => x.StaffMemberId);

            b.HasIndex(x => new { x.AlumnOrgLinkId, x.IsCancelled });
        }
    }
}
