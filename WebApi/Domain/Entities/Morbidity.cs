using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Morbidity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public ICollection<AlumnMorbidity> AlumnMorbidities { get; set; } = new List<AlumnMorbidity>();
        public ICollection<ExerciseContraindication> ExerciseContraindications { get; set; } = new List<ExerciseContraindication>();
    }
}
