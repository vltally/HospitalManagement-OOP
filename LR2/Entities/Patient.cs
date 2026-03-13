using System.IO;
using LR2.Abstractions;

namespace LR2.Entities
{
    public class Patient : HospitalMember
    {
        public string Illness { get; set; }
        public Doctor AssignedDoctor { get; private set; }
        public string PendingTreatment { get; private set; }
        public bool IsDischarged { get; private set; }

        public Patient() : base() { Illness = "Undiagnosed"; }
        
        // Requirement 6: 'base' keyword to call base constructor
        public Patient(string name, string illness) : base(name) 
        { 
            Illness = illness;
            IsDischarged = false;
        }

        // --- 5 Methods ---
        public void AssignDoctor(Doctor doctor)
        {
            AssignedDoctor = doctor;
            // Re-admission logic: If patient was discharged, reset their state
            if (IsDischarged)
            {
                IsDischarged = false;
                PendingTreatment = null;
            }
        }

        public void ReceivePrescription(string treatment)
        {
            PendingTreatment = treatment;
        }

        public void CompleteTreatment()
        {
            PendingTreatment = null;
        }

        public void Discharge(string reason)
        {
            IsDischarged = true;
            AssignedDoctor = null;
            PendingTreatment = $"Discharged: {reason}";
        }

        public override void PerformPrimaryRole()
        {
            // Patient specific role
        }

        // Requirement 5: 'new' modifier to hide inherited member
        public new void WriteToFile(string filePath)
        {
            File.AppendAllText(filePath, $"PATIENT RECORD: {GetStatus()}\n");
        }

        // Requirement 8: override base method
        public override string GetStatus()
        {
            string docName = AssignedDoctor != null ? AssignedDoctor.Name : "None";
            return base.GetStatus() + $" | Patient | Illness: {Illness} | Doc: {docName} | Status: {(IsDischarged ? "Discharged" : PendingTreatment ?? "Waiting")}";
        }
    }
}
