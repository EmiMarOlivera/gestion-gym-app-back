using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class SessionSetConfiguration : IEntityTypeConfiguration<SessionSet>
    {
        public void Configure(EntityTypeBuilder<SessionSet> b)
        {
            b.Property(x => x.PlannedWeightKg).HasPrecision(7, 2);
            b.Property(x => x.CorrectedWeightKg).HasPrecision(7, 2);

            b.HasOne(x => x.SessionExercise).WithMany(e => e.Sets)
                .HasForeignKey(x => x.SessionExerciseId).OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => new { x.SessionExerciseId, x.SetNumber }).IsUnique();
        }
    }
}
