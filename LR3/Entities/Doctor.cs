using LR3.Entities;

namespace LR3.Entities
{
    public sealed class Doctor : MedicalStaff
    {
        public string Specialty { get; set; }

        public Doctor() : base() { Specialty = "General"; }
        public Doctor(string name, string department, string specialty) : base(name, department) 
        { 
            Specialty = specialty; 
        }

        public void Prescribe(Patient patient, string treatment)
        {
            if (patient.AssignedDoctor == this && !patient.IsDischarged)
            {
                patient.ReceivePrescription(treatment);
            }
        }

        public override void ExecuteTreatment(Patient patient)
        {
            base.ExecuteTreatment(patient);
        }

        public override string GetStatus()
        {
            return base.GetStatus() + $" | DOCTOR | Spec: {Specialty}";
        }

        public override void PerformPrimaryRole() { }
        
        public void Diagnose(Patient patient, string newIllness) { patient.Illness = newIllness; }
        public void ConsultColleague() { }
    }
}
