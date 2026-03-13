using System;
using System.IO;
using System.Collections.Generic;
using LR3.Abstractions;

namespace LR3.Entities
{
    public class Patient : HospitalMember, IPatientActions
    {
        public string Illness { get; set; }
        public Doctor? AssignedDoctor { get; private set; }
        public string? PendingTreatment { get; private set; }
        public bool IsDischarged { get; private set; }

        public Patient() : base() { Illness = "Undiagnosed"; }
        
        public Patient(string name, string illness) : base(name) 
        { 
            Illness = illness;
        }

        // --- Requirement 3: Various Parameter Types ---

        // 1. Parameter by value & 2. Default parameter
        public void UpdateInfo(string newIllness, bool isEmergency = false)
        {
            this.Illness = newIllness;
            if (isEmergency) RaiseAction($"🚨 Emergency update for {Name}");
        }

        // 3. Out parameter
        public void GetMedicalSummary(out string summary)
        {
            summary = $"Patient {Name}, ID: {Id}, Diagnosis: {Illness}";
        }

        // 4. Params parameter
        public void LogHistory(params string[] symptoms)
        {
            string log = string.Join(", ", symptoms);
            RaiseAction($"Symptoms logged: {log}");
        }

        // 5. Ref parameter
        public void TransferRecords(ref string targetLocation)
        {
            RaiseAction($"Transferring records to {targetLocation}");
            targetLocation = "Transfer Completed: " + targetLocation;
        }

        // --- Requirement 1: Interface implementation ---
        public void RequestCheckup() => RaiseAction($"{Name} requested a checkup.");

        // --- Requirement 5: Anonymous Methods & Lambdas ---
        
        public void RunDemonstration()
        {
            // Anonymous Method 1
            MedicalActionHandler anon1 = delegate(string d) { 
                Console.WriteLine($"[ANON 1 LOG]: {d}"); 
            };
            
            // Anonymous Method 2
            Action<int> anon2 = delegate(int score) {
                if (score > 10) RaiseAction("High health score recorded (Anon)");
            };

            // Anonymous Method 3
            Predicate<string> anon3 = delegate(string s) {
                return s.Length > 20;
            };

            // Lambda 1
            Action<string> lambda1 = (msg) => Console.WriteLine($"[LAMBDA 1]: {msg}");
            
            // Lambda 2
            Func<int, int, int> lambda2 = (a, b) => a + b;

            // Lambda 3
            List<string> testList = new List<string> { "Vital", "Heart", "Stable" };
            var results = testList.FindAll(s => s.StartsWith("V"));

            // Executing to avoid warnings
            anon1("Start Demo");
            anon2(15);
            bool test = anon3("Very long medical record description");
            lambda1("Health check started");
            int sum = lambda2(5, 5);
        }

        public void AssignDoctor(Doctor doctor)
        {
            AssignedDoctor = doctor;
            if (IsDischarged)
            {
                IsDischarged = false;
                PendingTreatment = null;
            }
        }

        public void ReceivePrescription(string treatment) => PendingTreatment = treatment;
        public void CompleteTreatment() => PendingTreatment = null;
        public void Discharge(string reason)
        {
            IsDischarged = true;
            AssignedDoctor = null;
            PendingTreatment = $"Discharged: {reason}";
        }

        public override void PerformPrimaryRole() { }

        public new void WriteToFile(string filePath)
        {
            File.AppendAllText(filePath, $"PATIENT RECORD: {GetStatus()}\n");
        }

        public override string GetStatus()
        {
            string docName = AssignedDoctor != null ? AssignedDoctor.Name : "None";
            return base.GetStatus() + $" | Patient | Illness: {Illness} | Doc: {docName} | Status: {(IsDischarged ? "Discharged" : PendingTreatment ?? "Waiting")}";
        }
    }
}
