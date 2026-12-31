using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> b)
        {
            b.Property(x => x.Number).HasMaxLength(50).IsRequired();
            b.Property(x => x.FileBlobPath).HasMaxLength(500).IsRequired();

            b.HasOne(x => x.Payment).WithOne(p => p.Receipt)
                .HasForeignKey<Receipt>(x => x.PaymentId);

            b.HasIndex(x => x.Number).IsUnique();
        }
    }
}
