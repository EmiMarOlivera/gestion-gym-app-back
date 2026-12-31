using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class ScheduledEventConfiguration : IEntityTypeConfiguration<ScheduledEvent>
    {
        public void Configure(EntityTypeBuilder<ScheduledEvent> b)
        {
            b.Property(x => x.EventType).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.Attendance).HasConversion<string>().HasMaxLength(20);

            b.HasOne(x => x.AlumnOrgLink).WithMany(l => l.ScheduledEvents).HasForeignKey(x => x.AlumnOrgLinkId);
            b.HasOne(x => x.StaffMember).WithMany(s => s.ScheduledEvents).HasForeignKey(x => x.StaffMemberId);
            b.HasOne(x => x.Pattern).WithMany(p => p.Events)
                .HasForeignKey(x => x.PatternId).IsRequired(false);

            b.HasIndex(x => new { x.StaffMemberId, x.StartAt });      // calendario y superposición
            b.HasIndex(x => new { x.AlumnOrgLinkId, x.StartAt });     // próximas sesiones del alumno
            b.HasIndex(x => x.PatternId);
        }
    }
}
