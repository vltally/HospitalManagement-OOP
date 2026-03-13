# Laboratory Work 3: UML Diagram

This diagram illustrates the interface implementation, delegate patterns, and class hierarchy for the Hospital Management System in LR3.

```mermaid
classDiagram
    %% Interfaces
    class IHospitalEntity {
        <<interface>>
        +string Id
        +string Name
        +indexer[string key]
    }
    class IPatientActions {
        <<interface>>
        +RequestCheckup()
    }

    %% Base Abstract Class
    class HospitalMember {
        <<abstract>>
        +static HospitalMember Head
        +HospitalMember Next
        +MedicalActionHandler OnAction
        +indexer[int index]
        +indexer[string targetId]
        +virtual GetStatus()
        +abstract PerformPrimaryRole()
    }

    %% Delegate
    class MedicalActionHandler {
        <<delegate>>
        +(string actionDescription)
    }

    %% Derived Classes
    class MedicalStaff {
        <<abstract>>
        +string Department
        +ExecuteTreatment(Patient patient)
    }

    class Doctor {
        <<sealed>>
        +string Specialty
        +Prescribe(Patient patient, string treatment)
    }

    class Nurse {
        +int ExperienceYears
        +AdministerMeds(Patient patient)
    }

    class Patient {
        +string Illness
        +Doctor AssignedDoctor
        +string PendingTreatment
        +bool IsDischarged
        +UpdateInfo(string newIllness, bool isEmergency)
        +GetMedicalSummary(out string summary)
        +LogHistory(params string[] symptoms)
    }

    %% Relationships
    IPatientActions --|> IHospitalEntity : Inherits
    HospitalMember ..|> IHospitalEntity : Implements
    Patient ..|> IPatientActions : Implements
    MedicalStaff --|> HospitalMember : Inherits
    Doctor --|> MedicalStaff : Inherits
    Nurse --|> MedicalStaff : Inherits
    Patient --|> HospitalMember : Inherits
    
    HospitalMember ..> MedicalActionHandler : Uses
    Patient "0..*" --> "0..1" Doctor : AssignedTo
```
