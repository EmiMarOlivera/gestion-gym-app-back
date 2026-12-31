using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ProgressionFamily : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}
