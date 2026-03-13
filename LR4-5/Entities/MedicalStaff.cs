using System.Collections.Generic;
using LR4_5.Abstractions;

namespace LR4_5.Entities
{
    public abstract class MedicalStaff : HospitalMember
    {
        public string Department { get; set; } = "General";
        
        public MedicalStaff() : base() { }
        public MedicalStaff(string name, string department) : base(name) { Department = department; }
    }
}
