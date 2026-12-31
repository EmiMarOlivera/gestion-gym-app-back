using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class StaffMember : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid OrganizationId { get; set; }
        public OrgRole OrgRole { get; set; } = OrgRole.Admin;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset JoinedAt { get; set; }
        public DateTimeOffset? LeftAt { get; set; }
        public User User { get; set; } = null!;
        public Organization Organization { get; set; } = null!;
        public ICollection<Routine> CreatedRoutines { get; set; } = new List<Routine>();
        public ICollection<SchedulePattern> SchedulePatterns { get; set; } = new List<SchedulePattern>();
        public ICollection<ScheduledEvent> ScheduledEvents { get; set; } = new List<ScheduledEvent>();
        public ICollection<AgendaNote> AgendaNotes { get; set; } = new List<AgendaNote>();
    }
}
