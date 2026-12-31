using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ConsentRecord : BaseEntity
    {
        public Guid AlumnId { get; set; }
        public Guid? OrganizationId { get; set; }
        public ConsentType Type { get; set; }
        public string TextVersion { get; set; } = string.Empty;
        public DateTimeOffset AcceptedAt { get; set; }

        public Alumn Alumn { get; set; } = null!;
        public Organization? Organization { get; set; }
    }
}
