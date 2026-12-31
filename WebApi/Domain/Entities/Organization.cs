using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Organization : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public OrgType Type { get; set; } = OrgType.PtIndependent;
        public string UniqueCode { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public ICollection<StaffMember> StaffMembers { get; set; } = new List<StaffMember>();
        public ICollection<AlumnOrgLink> AlumnLinks { get; set; } = new List<AlumnOrgLink>();
        public ICollection<LinkInvitation> Invitations { get; set; } = new List<LinkInvitation>();
        public ICollection<ConsentRecord> Consents { get; set; } = new List<ConsentRecord>();
        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
        public ICollection<OrgFavoriteExercise> FavoriteExercises { get; set; } = new List<OrgFavoriteExercise>();
        public ICollection<Routine> Routines { get; set; } = new List<Routine>();
        public ICollection<AgendaNote> AgendaNotes { get; set; } = new List<AgendaNote>();
        public OrgPaymentAccount? PaymentAccount { get; set; }
    }

}
