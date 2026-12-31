using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> b)
        {
            b.Property(x => x.EntityName).HasMaxLength(100).IsRequired();
            b.Property(x => x.FieldName).HasMaxLength(100).IsRequired();
            b.Property(x => x.OldValue).HasMaxLength(2000);
            b.Property(x => x.NewValue).HasMaxLength(2000);
            b.Property(x => x.Action).HasMaxLength(20).IsRequired();

            b.HasOne(x => x.ActorUser).WithMany(u => u.AuditLogs).HasForeignKey(x => x.ActorUserId);

            b.HasIndex(x => new { x.AlumnId, x.ChangedAt });
            b.HasIndex(x => new { x.EntityName, x.EntityId });
        }
    }
}
