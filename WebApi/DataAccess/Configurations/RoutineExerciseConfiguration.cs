using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class RoutineExerciseConfiguration : IEntityTypeConfiguration<RoutineExercise>
    {
        public void Configure(EntityTypeBuilder<RoutineExercise> b)
        {
            b.Property(x => x.WeightKg).HasPrecision(7, 2);
            b.Property(x => x.Notes).HasMaxLength(500);

            b.HasOne(x => x.RoutineDay).WithMany(d => d.Exercises)
                .HasForeignKey(x => x.RoutineDayId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Exercise).WithMany(e => e.RoutineExercises)
                .HasForeignKey(x => x.ExerciseId);

            b.HasIndex(x => new { x.RoutineDayId, x.Position });
        }
    }
}
