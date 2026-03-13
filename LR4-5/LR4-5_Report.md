# Laboratory Work 4-5 Report: Entity Framework & Persistence

## Task Overview
Migrate the in-memory data management to a persistent SQLite database using Entity Framework Core (EF Core) with a Code First approach.

## Key Requirements Met
1.  **Code First Database**: Configured `HospitalDbContext` to automatically generate the SQLite schema.
2.  **CRUD Operations**: Implemented a complete `DataService` layer for creation, retrieval, updates, and deletion of records.
3.  **Navigation Properties**: Enabled lazy loading and eager loading for seamless entity traversal.
4.  **One-to-One Relationship**: Linked `Patient` entries to their unique `MedicalCard`.
5.  **One-to-Many Relationship**: Established the hierarchy where one `Doctor` manages many `Patients`.
6.  **Many-to-Many Relationship**: Implemented `Treatment` assignments where patients can receive multiple treatments, and treatments can be applied to many patients.

## UML Diagram (EF Core Relationships)
```mermaid
classDiagram
    Patient "1" -- "1" MedicalCard : Has
    Doctor "1" -- "*" Patient : Manages
    Patient "*" -- "*" Treatment : Receives
    
    class Patient {
        +int Id
        +string Name
        +int? DoctorId
    }
    class MedicalCard {
        +int Id
        +int PatientId
        +string BloodType
    }
    class Treatment {
        +int Id
        +string Name
    }
```
