using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class RoutineDay : BaseEntity
    {
        public Guid RoutineId { get; set; }
        public string Name { get; set; } = string.Empty;           
        public int Position { get; set; }

        public Routine Routine { get; set; } = null!;
        public ICollection<RoutineExercise> Exercises { get; set; } = new List<RoutineExercise>();
        public ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
    }
}
