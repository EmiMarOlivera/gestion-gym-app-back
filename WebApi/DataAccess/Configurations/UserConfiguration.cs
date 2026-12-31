using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> b)
        {
            b.Property(x => x.Email).HasMaxLength(256).IsRequired();
            b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            b.Property(x => x.ProviderSubject).HasMaxLength(200).IsRequired();
            b.Property(x => x.Role).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.AuthProvider).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.Phone).HasMaxLength(30);
            

            b.HasIndex(x => x.Email).IsUnique();
            b.HasIndex(x => x.ProviderSubject).IsUnique();

            b.HasOne(x => x.Alumn).WithOne(a => a.User)
                .HasForeignKey<Alumn>(a => a.UserId);
        }
    }
}
