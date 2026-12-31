using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class TrainingSession : BaseEntity
    {
        public Guid AlumnOrgLinkId { get; set; }
        public Guid RoutineDayId { get; set; }
        public Guid? ScheduledEventId { get; set; }                 
        public Guid RegisteredByUserId { get; set; }                // alumno o PT (RF-16.01)
        public SessionStatus Status { get; set; } = SessionStatus.InProgress;
        public DateTimeOffset StartedAt { get; set; }
        public DateTimeOffset? FinishedAt { get; set; }
        public int? DurationSeconds { get; set; }

        public AlumnOrgLink AlumnOrgLink { get; set; } = null!;
        public RoutineDay RoutineDay { get; set; } = null!;
        public User RegisteredByUser { get; set; } = null!;
        public ICollection<SessionExercise> Exercises { get; set; } = new List<SessionExercise>();
        public ScheduledEvent? ScheduledEvent { get; set; }

        public void Complete(DateTimeOffset now)
        {
            Status = SessionStatus.Completed;
            FinishedAt = now;
            DurationSeconds = (int)(now - StartedAt).TotalSeconds;
        }
    }
}
