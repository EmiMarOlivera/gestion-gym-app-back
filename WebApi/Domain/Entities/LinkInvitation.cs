using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class LinkInvitation : BaseEntity
    {
        public InvitationKind Kind { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid? AlumnId { get; set; }                          // null si el alumno aún no existe
        public string TargetEmail { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;       // único (nunca guardar el token plano)
        public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
        public DateTimeOffset IssuedAt { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }               // IssuedAt + 72 h
        public Guid? SupersededById { get; set; }
        public DateTimeOffset? ResolvedAt { get; set; }

        public Organization Organization { get; set; } = null!;
        public Alumn? Alumn { get; set; }
        public LinkInvitation? SupersededBy { get; set; }

        public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt;
    }
}
