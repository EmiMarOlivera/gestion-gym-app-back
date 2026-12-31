using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> b)
        {
            b.Property(x => x.Amount).HasPrecision(12, 2);
            b.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.Method).HasConversion<string>().HasMaxLength(20);

            b.HasOne(x => x.AlumnOrgLink).WithMany(l => l.Payments).HasForeignKey(x => x.AlumnOrgLinkId);
            b.HasOne(x => x.FeePlan).WithMany(f => f.Payments).HasForeignKey(x => x.FeePlanId);

            b.HasIndex(x => new { x.AlumnOrgLinkId, x.PeriodStart }).IsUnique();   // un pago por período
            b.HasIndex(x => new { x.Status, x.DueDate });                          // vencidos y próximos
        }
    }
}
