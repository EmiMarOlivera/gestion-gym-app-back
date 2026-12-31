using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class SessionExercise : BaseEntity
    {
        public Guid TrainingSessionId { get; set; }
        public Guid ExerciseId { get; set; }
        public int Position { get; set; }
        public string? Note { get; set; }                           // nota libre por ejercicio (RF-16.02)

        public TrainingSession TrainingSession { get; set; } = null!;
        public Exercise Exercise { get; set; } = null!;
        public ICollection<SessionSet> Sets { get; set; } = new List<SessionSet>();
    }
}
