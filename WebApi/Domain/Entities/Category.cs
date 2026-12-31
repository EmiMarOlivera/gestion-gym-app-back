using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;            // único: Espalda, Pecho, Piernas...

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}
