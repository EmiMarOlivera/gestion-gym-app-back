using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class AgendaNoteConfiguration : IEntityTypeConfiguration<AgendaNote>
    {
        public void Configure(EntityTypeBuilder<AgendaNote> b)
        {
            b.Property(x => x.Text).HasMaxLength(1000).IsRequired();

            b.HasOne(x => x.Organization).WithMany(o => o.AgendaNotes).HasForeignKey(x => x.OrganizationId);
            b.HasOne(x => x.StaffMember).WithMany(s => s.AgendaNotes).HasForeignKey(x => x.StaffMemberId);
            b.HasOne(x => x.AlumnOrgLink).WithMany(l => l.AgendaNotes)
                .HasForeignKey(x => x.AlumnOrgLinkId).IsRequired(false);

            b.HasIndex(x => new { x.StaffMemberId, x.DateFrom, x.DateTo });
        }
    }
}
