using System.IO;
using LR2.Abstractions;

namespace LR2.Entities
{
    public abstract class MedicalStaff : HospitalMember
    {
        public string Department { get; set; }

        public MedicalStaff() : base() { Department = "General"; }
        public MedicalStaff(string name, string department) : base(name) { Department = department; }

        // --- 5 Methods ---
        public override string GetStatus()
        {
            return base.GetStatus() + $" | Dept: {Department}";
        }

        // Requirement 7: sealed override (No child can override this specific WriteToFile now)
        public sealed override void WriteToFile(string filePath)
        {
            File.AppendAllText(filePath, $"STAFF RECORD: {GetStatus()}\n");
        }

        public virtual void ExecuteTreatment(Patient patient)
        {
            if (patient.PendingTreatment != null) patient.CompleteTreatment();
        }

        public override void PerformPrimaryRole() { }
        
        public void AttendMeeting() { /* Simulation */ }
        public void RequestSupplies() { /* Simulation */ }
    }
}
