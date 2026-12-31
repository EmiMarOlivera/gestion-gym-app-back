using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Equipment : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Kind { get; set; } = string.Empty;

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}
