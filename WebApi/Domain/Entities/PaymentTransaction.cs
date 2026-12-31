using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class PaymentTransaction : BaseEntity
    {
        public Guid PaymentId { get; set; }
        public string Provider { get; set; } = "MercadoPago";
        public string ExternalId { get; set; } = string.Empty;      // único: id del pago en Mercado Pago
        public string ProviderStatus { get; set; } = string.Empty;  // approved, pending, rejected...
        public decimal Amount { get; set; }
        public DateTimeOffset? ConfirmedAt { get; set; }

        public Payment Payment { get; set; } = null!;
    }
}
