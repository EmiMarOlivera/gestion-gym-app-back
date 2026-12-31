using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{

    public class FeePlan : BaseEntity
    {
        public Guid AlumnOrgLinkId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "UYU";
        public FeePeriod Period { get; set; }
        public int? DueDay { get; set; }                            // día del mes o de la semana; null si es PerSession
        public DateOnly ValidFrom { get; set; }
        public bool IsActive { get; set; } = true;

        public AlumnOrgLink AlumnOrgLink { get; set; } = null!;
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
