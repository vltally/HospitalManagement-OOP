# Laboratory Work 2 Report: OOP Foundations & Hierarchy

## Task Overview
Implement a comprehensive class hierarchy for the Hospital System, demonstrating core OOP principles such as inheritance, encapsulation, and polymorphism.

## Key Requirements Met
1.  **Class Hierarchy**: Created `HospitalMember` (base), `Patient`, and `Doctor` (derived).
2.  **Encapsulation**: Used properties with `get` and `set` for all data fields.
3.  **Constructors**: Implemented default and parameterized constructors across the hierarchy.
4.  **Member Hiding**: Demonstrated the `new` modifier to hide inherited members.
5.  **Base Access**: Used `base` keyword to call parent constructors and methods.
6.  **Sealed Classes**: Used `sealed` to prevent unintended inheritance or method overriding.
7.  **Polymorphism**: Overrode virtual methods using `override` for specialized behavior.
8.  **File I/O**: Implemented static methods for saving/loading patient records to text files.
9.  **Static Linked List**: Created a static component for tracking a linked list of objects.
10. **Material Design UI**: Transitioned from a console app to a WinForms GUI using Material Design principles.

## UML Diagram (LR2 Hierarchy)
```mermaid
classDiagram
    class HospitalMember {
        +string Name
        +virtual PerformTask()
    }
    class Patient {
        +string Illness
        +PerformTask() override
        +SaveToFile()
    }
    class Doctor {
        +string Specialty
        +PerformTask() override
    }
    HospitalMember <|-- Patient
    HospitalMember <|-- Doctor
    Patient "0..*" -- "1" Doctor : Treated By
```
