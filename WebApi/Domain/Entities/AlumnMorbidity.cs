using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AlumnMorbidity
    {
        public Guid AlumnId { get; set; }
        public Guid MorbidityId { get; set; }
        public bool IsActive { get; set; }                          // false hasta el consentimiento (RG-03)
        public Guid AddedBy { get; set; }
        public DateTimeOffset AddedAt { get; set; }

        public Alumn Alumn { get; set; } = null!;
        public Morbidity Morbidity { get; set; } = null!;
    }
}
