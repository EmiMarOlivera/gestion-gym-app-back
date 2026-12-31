using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class SessionExerciseConfiguration : IEntityTypeConfiguration<SessionExercise>
    {
        public void Configure(EntityTypeBuilder<SessionExercise> b)
        {
            b.Property(x => x.Note).HasMaxLength(500);

            b.HasOne(x => x.TrainingSession).WithMany(s => s.Exercises)
                .HasForeignKey(x => x.TrainingSessionId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Exercise).WithMany(e => e.SessionExercises)
                .HasForeignKey(x => x.ExerciseId);

            b.HasIndex(x => new { x.TrainingSessionId, x.Position });
            b.HasIndex(x => x.ExerciseId);      // progresión por ejercicio (CU26)
        }
    }
}
