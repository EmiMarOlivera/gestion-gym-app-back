using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class AlumnConfiguration : IEntityTypeConfiguration<Alumn>
    {
        public void Configure(EntityTypeBuilder<Alumn> b)
        {
            b.Property(x => x.UniqueCode).HasMaxLength(20).IsRequired();
            b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            b.Property(x => x.Email).HasMaxLength(256).IsRequired();
            b.Property(x => x.Phone).HasMaxLength(30);
            b.Property(x => x.Sex).HasMaxLength(20);
            b.Property(x => x.Goal).HasMaxLength(500);
            b.Property(x => x.Background).HasMaxLength(2000);
            b.Property(x => x.ContextNotes).HasMaxLength(2000);

            b.HasIndex(x => x.UniqueCode).IsUnique();
            b.HasIndex(x => x.Email).IsUnique().HasFilter("[Email] <> ''");   // RG-01

            // La relación 1:0..1 con User ya está en UserConfiguration
        }
    }
}
