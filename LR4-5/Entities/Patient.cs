using System.Collections.Generic;
using LR4_5.Abstractions;

namespace LR4_5.Entities
{
    public class Patient : HospitalMember
    {
        public string Illness { get; set; } = "Undiagnosed";
        public bool IsDischarged { get; set; }

        // --- Requirement 9: One-to-Many (Doctor -> Patients) ---
        public int? DoctorId { get; set; }
        public virtual Doctor? AssignedDoctor { get; set; }

        // --- Requirement 8: One-to-One (Patient <-> MedicalCard) ---
        public virtual MedicalCard? MedicalCard { get; set; }

        // --- Requirement 10: Many-to-Many (Patient <-> Treatments) ---
        public virtual ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();

        public Patient() : base() { }
        public Patient(string name, string illness) : base(name) { Illness = illness; }
    }
}
