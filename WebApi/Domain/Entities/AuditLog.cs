using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AuditLog : BaseEntity
    {
        public Guid ActorUserId { get; set; }
        public Guid? AlumnId { get; set; }
        public Guid? OrganizationId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public Guid EntityId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string Action { get; set; } = string.Empty;          // CREATE | UPDATE | DELETE | UNLINK
        public Guid CorrelationId { get; set; }
        public DateTimeOffset ChangedAt { get; set; }               // RG-05

        public User ActorUser { get; set; } = null!;
    }
}
