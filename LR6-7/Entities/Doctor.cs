using System.Collections.Generic;

namespace LR6_7.Entities
{
    public class Doctor : MedicalStaff
    {
        public string Specialty { get; set; } = "General";

        public virtual ICollection<Patient> ManagedPatients { get; set; } = new List<Patient>();

        public Doctor() : base() { }
        public Doctor(string name, string department, string specialty) : base(name, department) 
        { 
            Specialty = specialty; 
        }
    }
}
