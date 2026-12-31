using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class OrgPaymentAccount : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public string Provider { get; set; } = "MercadoPago";
        public string ExternalAccountId { get; set; } = string.Empty;
        public string TokenEnc { get; set; } = string.Empty;        // token OAuth cifrado / Key Vault
        public string Status { get; set; } = "Connected";           // Connected | Revoked
        public DateTimeOffset ConnectedAt { get; set; }

        public Organization Organization { get; set; } = null!;
    }
}
