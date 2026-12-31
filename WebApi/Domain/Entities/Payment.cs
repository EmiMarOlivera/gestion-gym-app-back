using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid AlumnOrgLinkId { get; set; }
        public Guid FeePlanId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "UYU";
        public DateOnly PeriodStart { get; set; }
        public DateOnly PeriodEnd { get; set; }
        public DateOnly DueDate { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public PaymentMethod? Method { get; set; }                  // null mientras no esté pagado
        public DateTimeOffset? PaidAt { get; set; }
        public Guid? RegisteredBy { get; set; }                     // PT que lo registró (pago manual)

        public AlumnOrgLink AlumnOrgLink { get; set; } = null!;
        public FeePlan FeePlan { get; set; } = null!;
        public Receipt? Receipt { get; set; }
        public ICollection<PaymentTransaction> Transactions { get; set; } = new List<PaymentTransaction>();

        public void MarkPaid(PaymentMethod method, DateTimeOffset now, Guid? registeredBy = null)
        {
            Status = PaymentStatus.Paid;
            Method = method;
            PaidAt = now;
            RegisteredBy = registeredBy;
        }

        public void MarkPendingAccreditation() => Status = PaymentStatus.PendingAccreditation;

        // Rechazo de la pasarela: vuelve a Pending o pasa a Overdue según el plazo
        public void RejectOnline(DateOnly today) =>
            Status = today > DueDate ? PaymentStatus.Overdue : PaymentStatus.Pending;
    }
}
