using System.Collections.Generic;
using LR4_5.Entities;

namespace LR4_5.Entities
{
    public class Doctor : MedicalStaff
    {
        public string Specialty { get; set; } = "General";

        // --- Requirement 9: One-to-Many (Doctor -> Patients) ---
        public virtual ICollection<Patient> ManagedPatients { get; set; } = new List<Patient>();

        public Doctor() : base() { }
        public Doctor(string name, string department, string specialty) : base(name, department) 
        { 
            Specialty = specialty; 
        }
    }
}
