using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Receipt : BaseEntity
    {
        public Guid PaymentId { get; set; }
        public string Number { get; set; } = string.Empty;          // único
        public string FileBlobPath { get; set; } = string.Empty;    // PDF en Azure Blob Storage
        public DateTimeOffset IssuedAt { get; set; }

        public Payment Payment { get; set; } = null!;
    }
}
