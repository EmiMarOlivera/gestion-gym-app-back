using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
    {
        public void Configure(EntityTypeBuilder<TrainingSession> b)
        {
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            b.HasOne(x => x.AlumnOrgLink).WithMany(l => l.TrainingSessions).HasForeignKey(x => x.AlumnOrgLinkId);
            b.HasOne(x => x.RoutineDay).WithMany(d => d.Sessions).HasForeignKey(x => x.RoutineDayId);
            b.HasOne(x => x.RegisteredByUser).WithMany().HasForeignKey(x => x.RegisteredByUserId);

            // 0..1 ↔ 0..1 con ScheduledEvent (EF agrega el índice único filtrado solo)
            b.HasOne(x => x.ScheduledEvent).WithOne(e => e.TrainingSession)
                .HasForeignKey<TrainingSession>(x => x.ScheduledEventId)
                .IsRequired(false);

            b.HasIndex(x => new { x.AlumnOrgLinkId, x.StartedAt });
        }
    }
}
