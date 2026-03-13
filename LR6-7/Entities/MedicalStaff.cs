using LR6_7.Abstractions;

namespace LR6_7.Entities
{
    public abstract class MedicalStaff : HospitalMember
    {
        public string Department { get; set; } = "General";
        
        public MedicalStaff() : base() { }
        public MedicalStaff(string name, string department) : base(name) { Department = department; }
    }
}
