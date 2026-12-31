using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class SessionSet : BaseEntity
    {
        public Guid SessionExerciseId { get; set; }
        public int SetNumber { get; set; }
        public int PlannedReps { get; set; }
        public decimal? PlannedWeightKg { get; set; }
        public bool Completed { get; set; }

        // Corrección del PT (RF-16.05)
        public int? CorrectedReps { get; set; }
        public decimal? CorrectedWeightKg { get; set; }
        public Guid? CorrectedBy { get; set; }
        public DateTimeOffset? CorrectedAt { get; set; }

        public SessionExercise SessionExercise { get; set; } = null!;

        public int EffectiveReps() => CorrectedReps ?? PlannedReps;
        public decimal? EffectiveWeightKg() => CorrectedWeightKg ?? PlannedWeightKg;
    }
}
