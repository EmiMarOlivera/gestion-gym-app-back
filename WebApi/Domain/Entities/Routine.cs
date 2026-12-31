using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Routine : BaseEntity
    {
        public Guid OrganizationId { get; set; }                    // dueña de la rutina (RG-06)
        public Guid AlumnOrgLinkId { get; set; }                    // asignada a un vínculo (RG-04)
        public Guid CreatedByStaffId { get; set; }
        public string Title { get; set; } = string.Empty;
        public RoutineStatus Status { get; set; } = RoutineStatus.Active;

        public Organization Organization { get; set; } = null!;
        public AlumnOrgLink AlumnOrgLink { get; set; } = null!;
        public StaffMember CreatedByStaff { get; set; } = null!;
        public ICollection<RoutineDay> Days { get; set; } = new List<RoutineDay>();
    }
}
