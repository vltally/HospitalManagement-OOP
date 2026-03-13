using System;
using LR3.Abstractions;
using LR3.Entities;
using LR3.Logic;

namespace LR3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== HOSPITAL MANAGEMENT SYSTEM: LR3 (Interfaces & Functional) ===\n");

            // 1. Setup Logic and Entities
            var registrar = new HospitalRegistrar();
            
            var doctor = new Doctor("Dr. Gregory House", "Diagnostics", "Infectious Disease");
            var patient = new Patient("John Heart-Active", "Heart Condition");
            var nurse = new Nurse("Nurse Joy", "General", 5);

            // 2. Demonstrate Requirement 2: Delegates & Events
            registrar.AttachService(doctor);
            registrar.AttachService(patient);
            registrar.AttachService(nurse);

            Console.WriteLine("[DEMO] Requirement 2: Event Handling via Delegates");
            patient.AssignDoctor(doctor);
            doctor.Prescribe(patient, "Aspirin 100mg");
            nurse.AdministerMeds(patient);
            Console.WriteLine();

            // 3. Demonstrate Requirement 3: Parameter Types
            Console.WriteLine("[DEMO] Requirement 3: Various Parameter Types");
            
            // Value & Default
            patient.UpdateInfo("Stable Heart Condition", isEmergency: true);
            
            // Out Parameter
            string medicalSummary;
            patient.GetMedicalSummary(out medicalSummary);
            Console.WriteLine($"Out Param Result: {medicalSummary}");
            
            // Params Array
            patient.LogHistory("Chest pain", "Shortness of breath", "Dizziness");
            
            // Ref Parameter
            string location = "Central Archive";
            patient.TransferRecords(ref location);
            Console.WriteLine($"Ref Param Updated: {location}");
            Console.WriteLine();

            // 4. Demonstrate Requirement 4: Custom Indexers
            Console.WriteLine("[DEMO] Requirement 4: Linked List & Custom Indexers");
            
            // Access by linked list position (indexer 1)
            HospitalMember? secondMember = patient[1];
            Console.WriteLine($"Member at Index 1: {secondMember?.Name ?? "Null"}");
            
            // Access by ID (indexer 2)
            string targetId = doctor.Id;
            HospitalMember? foundById = patient[targetId];
            Console.WriteLine($"Member found by ID [{targetId}]: {foundById?.Name ?? "Null"}");
            
            // Interface Indexer implementation
            IHospitalEntity entity = patient;
            Console.WriteLine($"Interface Indexer ['TypeName']: {entity["TypeName"]}");
            Console.WriteLine();

            // 5. Demonstrate Requirement 5: Anonymous Methods & Lambdas
            Console.WriteLine("[DEMO] Requirement 5: Functional Programming Demonstration");
            patient.RunDemonstration();
            
            Console.WriteLine("\n--- FINAL ACTION LOGS FROM REGISTRAR ---");
            registrar.DisplayLogs();

            Console.WriteLine("\n=== DEMONSTRATION COMPLETED ===");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}