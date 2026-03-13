using LR2.Entities;

namespace LR2.Entities
{
    // Requirement 7: sealed class (No one can inherit from Doctor)
    public sealed class Doctor : MedicalStaff
    {
        public string Specialty { get; set; }

        public Doctor() : base() { Specialty = "General"; }
        public Doctor(string name, string department, string specialty) : base(name, department) 
        { 
            Specialty = specialty; 
        }

        // --- 5 Methods ---
        public void Prescribe(Patient patient, string treatment)
        {
            if (patient.AssignedDoctor == this && !patient.IsDischarged)
            {
                patient.ReceivePrescription(treatment);
            }
        }

        public override void ExecuteTreatment(Patient patient)
        {
            // Doctor does complex execution
            base.ExecuteTreatment(patient);
        }

        public override string GetStatus()
        {
            // Requirement 6: base access
            return base.GetStatus() + $" | DOCTOR | Spec: {Specialty}";
        }

        public override void PerformPrimaryRole() { /* Specific medicine logic */ }
        
        public void Diagnose(Patient patient, string newIllness) { patient.Illness = newIllness; }
        public void ConsultColleague() { /* Simulation */ }
    }
}
