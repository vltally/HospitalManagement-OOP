using System.IO;
using LR3.Abstractions;

namespace LR3.Entities
{
    public abstract class MedicalStaff : HospitalMember
    {
        public string Department { get; set; }

        public MedicalStaff() : base() { Department = "General"; }
        public MedicalStaff(string name, string department) : base(name) { Department = department; }

        public override string GetStatus()
        {
            return base.GetStatus() + $" | Dept: {Department}";
        }

        public sealed override void WriteToFile(string filePath)
        {
            File.AppendAllText(filePath, $"STAFF RECORD: {GetStatus()}\n");
        }

        public virtual void ExecuteTreatment(Patient patient)
        {
            if (patient.PendingTreatment != null) patient.CompleteTreatment();
        }

        public override void PerformPrimaryRole() { }
        
        public void AttendMeeting() { }
        public void RequestSupplies() { }
    }
}
