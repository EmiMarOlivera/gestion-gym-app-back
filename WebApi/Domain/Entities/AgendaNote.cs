using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AgendaNote : BaseEntity
    {
        public Guid OrganizationId { get; set; }
        public Guid StaffMemberId { get; set; }
        public Guid? AlumnOrgLinkId { get; set; }                   // opcional: asociada a un alumno
        public DateOnly DateFrom { get; set; }
        public DateOnly DateTo { get; set; }
        public string Text { get; set; } = string.Empty;

        public Organization Organization { get; set; } = null!;
        public StaffMember StaffMember { get; set; } = null!;
        public AlumnOrgLink? AlumnOrgLink { get; set; }
    }
}
