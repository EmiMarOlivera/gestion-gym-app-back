using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class OrgFavoriteExercise
    {
        public Guid OrganizationId { get; set; }
        public Guid ExerciseId { get; set; }
        public DateTimeOffset AddedAt { get; set; }

        public Organization Organization { get; set; } = null!;
        public Exercise Exercise { get; set; } = null!;
    }
}
