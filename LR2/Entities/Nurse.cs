using LR2.Entities;

namespace LR2.Entities
{
    public class Nurse : MedicalStaff
    {
        public int ExperienceYears { get; set; }

        public Nurse() : base() { ExperienceYears = 0; }
        public Nurse(string name, string department, int experience) : base(name, department)
        {
            ExperienceYears = experience;
        }

        // --- 5 Methods ---
        public override void ExecuteTreatment(Patient patient)
        {
            // Nurse standard execution
            base.ExecuteTreatment(patient);
        }

        public override string GetStatus()
        {
            return base.GetStatus() + $" | NURSE | Exp: {ExperienceYears} yrs";
        }

        public override void PerformPrimaryRole() { /* Specific nursing logic */ }
        
        public void TakeVitals(Patient patient) { /* Simulation */ }
        public void PrepareRoom() { /* Simulation */ }
        public void AdministerMeds(Patient patient) { ExecuteTreatment(patient); }
    }
}
