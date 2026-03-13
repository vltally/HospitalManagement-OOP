using System.Collections.Generic;
using LR6_7.Abstractions;

namespace LR6_7.Entities
{
    public class Patient : HospitalMember
    {
        public string Illness { get; set; } = "Undiagnosed";
        public bool IsDischarged { get; set; }

        public int? DoctorId { get; set; }
        public virtual Doctor? AssignedDoctor { get; set; }

        public virtual MedicalCard? MedicalCard { get; set; }

        public virtual ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();

        public Patient() : base() { }
        public Patient(string name, string illness) : base(name) { Illness = illness; }
    }
}
