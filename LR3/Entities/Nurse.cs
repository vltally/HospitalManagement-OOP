using LR3.Entities;

namespace LR3.Entities
{
    public class Nurse : MedicalStaff
    {
        public int ExperienceYears { get; set; }

        public Nurse() : base() { ExperienceYears = 0; }
        public Nurse(string name, string department, int experience) : base(name, department)
        {
            ExperienceYears = experience;
        }

        public override void ExecuteTreatment(Patient patient)
        {
            base.ExecuteTreatment(patient);
        }

        public override string GetStatus()
        {
            return base.GetStatus() + $" | NURSE | Exp: {ExperienceYears} yrs";
        }

        public override void PerformPrimaryRole() { }
        
        public void TakeVitals(Patient patient) { }
        public void PrepareRoom() { }
        public void AdministerMeds(Patient patient) { ExecuteTreatment(patient); }
    }
}
