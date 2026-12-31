using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ScheduledEvent : BaseEntity
    {
        public Guid AlumnOrgLinkId { get; set; }
        public Guid StaffMemberId { get; set; }
        public Guid? PatternId { get; set; }                        // null = evento puntual
        public EventType EventType { get; set; } = EventType.Session;
        public DateTimeOffset StartAt { get; set; }
        public DateTimeOffset EndAt { get; set; }
        public EventStatus Status { get; set; } = EventStatus.Scheduled;
        public bool IsException { get; set; }                       // modificado puntualmente (RF-18.02)
        public Attendance Attendance { get; set; } = Attendance.Pending;
        public DateTimeOffset? AttendanceMarkedAt { get; set; }

        public AlumnOrgLink AlumnOrgLink { get; set; } = null!;
        public StaffMember StaffMember { get; set; } = null!;
        public SchedulePattern? Pattern { get; set; }
        public TrainingSession? TrainingSession { get; set; }       // sesión registrada ese día (0..1)

        public void Cancel()
        {
            Status = EventStatus.Cancelled;
            IsException = true;
        }

        public void Reschedule(DateTimeOffset newStart, DateTimeOffset newEnd)
        {
            StartAt = newStart;
            EndAt = newEnd;
            IsException = true;
        }

        public void MarkAttendance(Attendance value, DateTimeOffset now)
        {
            Attendance = value;
            AttendanceMarkedAt = now;
        }
    }
}
