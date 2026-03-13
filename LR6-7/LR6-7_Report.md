# Laboratory Work 6-7 Report: Advanced LINQ & Analytics

## Task Overview
Integrate complex data querying and analytical tools into the Hospital Management System using .NET LINQ.

## Key Requirements Met
1.  **Filtering & Sorting**: Used `Where` and `OrderBy` for dynamic patient lists.
2.  **Data Grouping**: Aggregated patients by their medical condition using the `group` operator.
3.  **Relational Joins**: Performed cross-table joins between patients and doctors using `join`.
4.  **Anonymous Types**: Streamlined UI data transfer by returning anonymous projections from queries.
5.  **Extension Methods**: Utilized fluent LINQ syntax for all internal data processing.
6.  **Query Methods (Aggregate)**: Calculated `Max`, `Min`, `Avg`, `Count`, and `Sum` for hospital-wide statistics.
7.  **Set Operations**: Implemented logical operations (`Union`, `Intersect`, `Except`) to compare medical data cohorts.

## UML Diagram (Analytics Layer)
```mermaid
classDiagram
    class DataService {
        +GetHospitalStats()
        +GetActivePatients()
        +GetSetOperationsDemo()
    }
    class Form1 {
        +SetupLinqTab()
        +SetupSetOpsTab()
    }
    Form1 --> DataService : Queries
```
