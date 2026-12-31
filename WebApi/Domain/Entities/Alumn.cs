using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Alumn : BaseEntity
    {
        public Guid? UserId { get; set; }                           // null hasta aceptar invitación
        public string UniqueCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateOnly? BirthDate { get; set; }
        public string Sex { get; set; } = string.Empty;
        public string Goal { get; set; } = string.Empty;
        public string Background { get; set; } = string.Empty;
        public string ContextNotes { get; set; } = string.Empty;
        public bool MedicalHistoryPending { get; set; }

        public User? User { get; set; }
        public ICollection<AlumnOrgLink> OrgLinks { get; set; } = new List<AlumnOrgLink>();
        public ICollection<LinkInvitation> Invitations { get; set; } = new List<LinkInvitation>();
        public ICollection<ConsentRecord> Consents { get; set; } = new List<ConsentRecord>();
        public ICollection<AlumnMorbidity> Morbidities { get; set; } = new List<AlumnMorbidity>();

        public bool IsActivated() => UserId != null;
    }

}
