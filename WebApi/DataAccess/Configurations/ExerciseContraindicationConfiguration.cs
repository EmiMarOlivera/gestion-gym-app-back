using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class ExerciseContraindicationConfiguration : IEntityTypeConfiguration<ExerciseContraindication>
    {
        public void Configure(EntityTypeBuilder<ExerciseContraindication> b)
        {
            b.HasKey(x => new { x.ExerciseId, x.MorbidityId });
            b.Property(x => x.Reason).HasMaxLength(500).IsRequired();

            b.HasOne(x => x.Exercise).WithMany(e => e.Contraindications).HasForeignKey(x => x.ExerciseId);
            b.HasOne(x => x.Morbidity).WithMany(m => m.ExerciseContraindications).HasForeignKey(x => x.MorbidityId);
        }
    }
}
