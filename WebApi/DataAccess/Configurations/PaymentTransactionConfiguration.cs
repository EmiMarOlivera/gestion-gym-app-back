using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<PaymentTransaction> b)
        {
            b.Property(x => x.Provider).HasMaxLength(50).IsRequired();
            b.Property(x => x.ExternalId).HasMaxLength(100).IsRequired();
            b.Property(x => x.ProviderStatus).HasMaxLength(50).IsRequired();
            b.Property(x => x.Amount).HasPrecision(12, 2);

            b.HasOne(x => x.Payment).WithMany(p => p.Transactions).HasForeignKey(x => x.PaymentId);

            b.HasIndex(x => x.ExternalId).IsUnique();     // idempotencia del webhook
        }
    }
}
