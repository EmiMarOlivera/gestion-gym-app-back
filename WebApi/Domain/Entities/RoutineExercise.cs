using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class RoutineExercise : BaseEntity
    {
        public Guid RoutineDayId { get; set; }
        public Guid ExerciseId { get; set; }
        public int Position { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public decimal? WeightKg { get; set; }
        public int RestSeconds { get; set; }
        public string? Notes { get; set; }

        public RoutineDay RoutineDay { get; set; } = null!;
        public Exercise Exercise { get; set; } = null!;
    }
}
