using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class RoutineDayConfiguration : IEntityTypeConfiguration<RoutineDay>
    {
        public void Configure(EntityTypeBuilder<RoutineDay> b)
        {
            b.Property(x => x.Name).HasMaxLength(100).IsRequired();

            b.HasOne(x => x.Routine).WithMany(r => r.Days)
                .HasForeignKey(x => x.RoutineId).OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => new { x.RoutineId, x.Position });
        }
    }
}
