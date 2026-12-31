using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> b)
        {
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.HasQueryFilter(x => !x.IsDeleted);

            b.HasMany(x => x.Categories).WithMany(c => c.Exercises)
                .UsingEntity(j => j.ToTable("ExerciseCategory"));
            b.HasMany(x => x.Equipment).WithMany(e => e.Exercises)
                .UsingEntity(j => j.ToTable("ExerciseEquipment"));
            b.Property(x => x.Description).HasMaxLength(2000);
            b.Property(x => x.ImageBlobPath).HasMaxLength(500);
            b.Property(x => x.VideoBlobPath).HasMaxLength(500);

            b.HasOne(x => x.Organization).WithMany(o => o.Exercises)
                .HasForeignKey(x => x.OrganizationId);
            b.HasOne(x => x.ProgressionFamily).WithMany(p => p.Exercises)
                .HasForeignKey(x => x.ProgressionFamilyId);

            b.HasIndex(x => x.OrganizationId);
        }
    }
}
