using LR4_5.Entities;

namespace LR4_5.Entities
{
    public class Nurse : MedicalStaff
    {
        public int ExperienceYears { get; set; }

        public Nurse() : base() { }
        public Nurse(string name, string department, int experience) : base(name, department)
        {
            ExperienceYears = experience;
        }
    }
}
