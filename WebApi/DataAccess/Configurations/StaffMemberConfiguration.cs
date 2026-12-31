using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class StaffMemberConfiguration : IEntityTypeConfiguration<StaffMember>
    {
        public void Configure(EntityTypeBuilder<StaffMember> b)
        {
            b.Property(x => x.OrgRole).HasConversion<string>().HasMaxLength(30);

            b.HasOne(x => x.User).WithMany(u => u.StaffMemberships)
                .HasForeignKey(x => x.UserId);
            b.HasOne(x => x.Organization).WithMany(o => o.StaffMembers)
                .HasForeignKey(x => x.OrganizationId);

            b.HasIndex(x => new { x.UserId, x.OrganizationId }).IsUnique();
        }
    }
}
