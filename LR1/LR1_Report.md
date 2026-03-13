# Laboratory Work 1 Report: Basic Hospital Concepts

## Task Overview
The goal of LR1 was to establish the fundamental domain model for a Hospital Management System. This involved identifying core entities and their initial interactions in a console-based environment.

## Accomplishments
- Defined initial entities: `Patient` and `Doctor`.
- Established basic console interaction for data entry.
- Outlined the primary workflow: Appointment scheduling.

## UML Diagram (Initial Concepts)
```mermaid
classDiagram
    class Patient {
        +string Name
        +string Illness
    }
    class Doctor {
        +string Name
        +string Specialty
    }
    Patient --> Doctor : Assigned
```
