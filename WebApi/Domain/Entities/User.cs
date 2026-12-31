using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public AuthProvider AuthProvider { get; set; }
        public string ProviderSubject { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset? LastLoginAt { get; set; }
        public Alumn? Alumn { get; set; }
        public ICollection<StaffMember> StaffMemberships { get; set; } = new List<StaffMember>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }

}
