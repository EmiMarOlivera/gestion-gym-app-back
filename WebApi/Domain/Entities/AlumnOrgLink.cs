using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AlumnOrgLink : BaseEntity
    {
        public Guid AlumnId { get; set; }
        public Guid OrganizationId { get; set; }
        public LinkStatus Status { get; set; } = LinkStatus.Active;
        public Guid WaiverConsentId { get; set; }
        public string InitiatedBy { get; set; } = string.Empty;    // "PT" | "STUDENT"
        public DateTimeOffset LinkedAt { get; set; }
        public DateTimeOffset? UnlinkedAt { get; set; }
        public string? UnlinkedBy { get; set; }
        public Alumn Alumn { get; set; } = null!;
        public Organization Organization { get; set; } = null!;
        public ConsentRecord WaiverConsent { get; set; } = null!;
        public ICollection<Routine> Routines { get; set; } = new List<Routine>();
        public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
        public ICollection<SchedulePattern> SchedulePatterns { get; set; } = new List<SchedulePattern>();
        public ICollection<ScheduledEvent> ScheduledEvents { get; set; } = new List<ScheduledEvent>();
        public ICollection<AgendaNote> AgendaNotes { get; set; } = new List<AgendaNote>();
        public ICollection<FeePlan> FeePlans { get; set; } = new List<FeePlan>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
