using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class OrgFavoriteExerciseConfiguration : IEntityTypeConfiguration<OrgFavoriteExercise>
    {
        public void Configure(EntityTypeBuilder<OrgFavoriteExercise> b)
        {
            b.HasKey(x => new { x.OrganizationId, x.ExerciseId });

            b.HasOne(x => x.Organization).WithMany(o => o.FavoriteExercises).HasForeignKey(x => x.OrganizationId);
            b.HasOne(x => x.Exercise).WithMany(e => e.Favorites).HasForeignKey(x => x.ExerciseId);
        }
    }
}
