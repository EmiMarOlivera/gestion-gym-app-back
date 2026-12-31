using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class SchedulePattern : BaseEntity
    {
        public Guid AlumnOrgLinkId { get; set; }
        public Guid StaffMemberId { get; set; }
        public DaysOfWeek DaysOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly? ValidTo { get; set; }
        public bool IsCancelled { get; set; }

        public AlumnOrgLink AlumnOrgLink { get; set; } = null!;
        public StaffMember StaffMember { get; set; } = null!;
        public ICollection<ScheduledEvent> Events { get; set; } = new List<ScheduledEvent>();
    }
}
