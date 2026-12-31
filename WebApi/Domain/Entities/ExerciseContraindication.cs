using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ExerciseContraindication
    {
        public Guid ExerciseId { get; set; }                        
        public Guid MorbidityId { get; set; }                       
        public string Reason { get; set; } = string.Empty;

        public Exercise Exercise { get; set; } = null!;
        public Morbidity Morbidity { get; set; } = null!;           
    }
}
