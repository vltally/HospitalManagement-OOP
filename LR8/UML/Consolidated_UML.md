# Hospital Project: Consolidated UML Diagrams (LR2 - LR7)

## Laboratory Work 2: OOP Hierarchy
```mermaid
classDiagram
    class HospitalMember {
        +string Name
        +virtual PerformTask()
    }
    class Patient {
        +string Illness
        +PerformTask() override
    }
    class Doctor {
        +string Specialty
        +PerformTask() override
    }
    HospitalMember <|-- Patient
    HospitalMember <|-- Doctor
```

## Laboratory Work 3: Interfaces & Delegates
```mermaid
classDiagram
    class IHospitalEntity {
        <<interface>>
        +int Id
        +string Name
    }
    class MedicalActionHandler {
        <<delegate>>
    }
    Patient ..|> IHospitalEntity
    Doctor ..|> IHospitalEntity
```

## Laboratory Work 4-5: Database Relationships (EF Core)
```mermaid
classDiagram
    Patient "1" -- "1" MedicalCard : Has
    Doctor "1" -- "*" Patient : Manages
    Patient "*" -- "*" Treatment : Receives
```

## Laboratory Work 6-7: Analytics Architecture
```mermaid
classDiagram
    class DataService {
        +GetHospitalStats()
        +GetSetOperationsDemo()
    }
    class Form1 {
        +SetupLinqTab()
    }
    Form1 --> DataService : Advanced Queries
```
