using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    [Flags]
    public enum DaysOfWeek
    {
        None = 0,
        Mon = 1,
        Tue = 2,
        Wed = 4,
        Thu = 8,
        Fri = 16,
        Sat = 32,
        Sun = 64
    }
}
