using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Configurations
{
    public class OrgPaymentAccountConfiguration : IEntityTypeConfiguration<OrgPaymentAccount>
    {
        public void Configure(EntityTypeBuilder<OrgPaymentAccount> b)
        {
            b.Property(x => x.Provider).HasMaxLength(50).IsRequired();
            b.Property(x => x.ExternalAccountId).HasMaxLength(100).IsRequired();
            b.Property(x => x.TokenEnc).HasMaxLength(2000).IsRequired();
            b.Property(x => x.Status).HasMaxLength(20).IsRequired();

            b.HasOne(x => x.Organization).WithOne(o => o.PaymentAccount)
                .HasForeignKey<OrgPaymentAccount>(x => x.OrganizationId);

            b.HasIndex(x => x.OrganizationId).IsUnique();
        }
    }
}
