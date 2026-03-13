# HospitalApp UML Class Diagram (Functional Flow)

```mermaid
classDiagram
    class HospitalMember {
        <<Abstract>>
        +static HospitalMember Head$
        +HospitalMember Next
        +string Id
        +string Name
        +HospitalMember()
        +HospitalMember(name)
        +static ViewLinkedList()
        +virtual GetStatus() string
        +virtual WriteToFile(filePath)
        +virtual ReadFromFile(filePath) string
        +abstract PerformPrimaryRole()
    }

    class Patient {
        +string Illness
        +Doctor AssignedDoctor
        +string PendingTreatment
        +bool IsDischarged
        +Patient()
        +Patient(name, illness)
        +override GetStatus() string
        +override PerformPrimaryRole()
        +AssignDoctor(doctor)
        +ReceivePrescription(treatment)
        +CompleteTreatment()
        +Discharge(reason)
        +new WriteToFile(filePath)
    }

    class MedicalStaff {
        <<Abstract>>
        +string Department
        +MedicalStaff()
        +MedicalStaff(name, dept)
        +override GetStatus() string
        +sealed override WriteToFile(filePath)
        +virtual ExecuteTreatment(patient)
        +AttendMeeting()
        +RequestSupplies()
    }

    class Doctor {
        <<Sealed>>
        +string Specialty
        +Doctor()
        +Doctor(name, dept, spec)
        +override GetStatus() string
        +override ExecuteTreatment(patient)
        +Prescribe(patient, treatment)
        +Diagnose(patient, illness)
        +ConsultColleague()
    }

    class Nurse {
        +int ExperienceYears
        +Nurse()
        +Nurse(name, dept, exp)
        +override GetStatus() string
        +override ExecuteTreatment(patient)
        +TakeVitals(patient)
        +PrepareRoom()
        +AdministerMeds(patient)
    }

    HospitalMember <|-- Patient
    HospitalMember <|-- MedicalStaff
    MedicalStaff <|-- Doctor
    MedicalStaff <|-- Nurse
    HospitalMember "1" -- "0..1" HospitalMember : Next
    Patient --> Doctor : AssignedDoctor
```
