# Hospital Pro: Detailed Project Evolution (LR3 - LR7)

This document contains **exact code snippets** from the final implementation, organized by laboratory work and requirement number. These can be used directly in your final report.

---

## 🏛️ Laboratory Work 3: Interfaces & Functional Programming

### 1. Interface Standards (Req 1)
Implemented interfaces for unified behavior across different hospital roles.
```csharp
// c:\...\LR3\Abstractions\IHospitalEntity.cs
public interface IHospitalEntity {
    string Id { get; }
    string Name { get; set; }
    string this[string key] { get; } // Interface indexer
}

public interface IPatientActions : IHospitalEntity {
    void RequestCheckup();
}
```

### 2. Events & Delegates (Req 2)
Decoupled medical actions from the UI using a custom event-handler pattern.
```csharp
// c:\...\LR3\Abstractions\HospitalMember.cs
public delegate void MedicalActionHandler(string actionDescription);

public abstract class HospitalMember : IHospitalEntity {
    public event MedicalActionHandler? OnAction;
    protected void RaiseAction(string desc) => OnAction?.Invoke(desc);
}
```

### 3. Custom Indexers (Req 4)
Added dual indexers for accessing the internal linked list by position or unique ID.
```csharp
// c:\...\LR3\Abstractions\HospitalMember.cs
public HospitalMember? this[int index] {
    get {
        var current = Head;
        for (int i = 0; i < index && current != null; i++) current = current.Next;
        return current;
    }
}

public HospitalMember? this[string targetId] {
    get {
        var current = Head;
        while (current != null) {
            if (current.Id == targetId) return current;
            current = current.Next;
        }
        return null;
    }
}
```

### 4. Lambdas & Anonymous Methods (Req 5)
Integrated modern functional programming for data filtering.
```csharp
// c:\...\LR3\Logic\HospitalRegistrar.cs
// Lambda for event handling
member.OnAction += (desc) => {
    string entry = $"[REGISTRAR] {DateTime.Now:HH:mm:ss}: {desc}";
    _actionLogs.Add(entry);
};

// Predicate-based search
public HospitalMember? FindFirst(Func<HospitalMember, bool> predicate) {
    var current = HospitalMember.Head;
    while (current != null) {
        if (predicate(current)) return current;
        current = current.Next;
    }
    return null;
}
```

---

## 💾 Laboratory Work 4-5: Entity Framework Core

### 1. Relationship Mapping (Req 8, 9, 10)
Defined the database schema using Fluent API in `DbContext`.
```csharp
// c:\...\LR4-5\Data\HospitalDbContext.cs
protected override void OnModelCreating(ModelBuilder modelBuilder) {
    // 1:1 Relationship (Patient to MedicalCard)
    modelBuilder.Entity<Patient>()
        .HasOne(p => p.MedicalCard).WithOne(mc => mc.Patient)
        .HasForeignKey<MedicalCard>(mc => mc.PatientId);

    // 1:N Relationship (Doctor to Patients)
    modelBuilder.Entity<Doctor>()
        .HasMany(d => d.ManagedPatients).WithOne(p => p.AssignedDoctor)
        .HasForeignKey(p => p.DoctorId);

    // N:M Relationship (Patient to Treatments)
    modelBuilder.Entity<Patient>()
        .HasMany(p => p.Treatments).WithMany(t => t.Recipients);
}
```

### 2. Service Layer CRUD
Encapsulated data logic using the built-in DbContext functionality.
```csharp
// c:\...\LR4-5\Data\DataService.cs
public void AddPatient(Patient p) {
    _db.Patients.Add(p);
    _db.SaveChanges();
}

public void DeletePatient(int id) {
    var p = _db.Patients.Find(id);
    if (p != null) {
        _db.Patients.Remove(p);
        _db.SaveChanges();
    }
}
```

---

## 📊 Laboratory Work 6-7: Advanced LINQ

### 1. Relational Joins & Anonymous Types (Req 12, 13)
Performing cross-table queries to link patients with their assigned specialists.
```csharp
// c:\...\LR6-7\Data\DataService.cs
public dynamic GetPatientDoctorPairs() {
    return (from p in _db.Patients
            join d in _db.Doctors on p.DoctorId equals d.Id
            select new { 
                Patient = p.Name, 
                Doctor = d.Name, 
                Specialty = d.Specialty 
            }).ToList();
}
```

### 2. Mathematical Aggregates (Req 15, 19)
Using LINQ to extract meaningful hospital metrics in real-time.
```csharp
// c:\...\LR6-7\Data\DataService.cs
public string GetHospitalStats() {
    int total = _db.Patients.Count();
    double avgExp = _db.Nurses.Average(n => n.ExperienceYears);
    
    // Max/Min logic
    var busiestDoc = _db.Doctors
        .OrderByDescending(d => d.ManagedPatients.Count)
        .Select(d => d.Name)
        .FirstOrDefault() ?? "None";

    return $"Total: {total} | Avg Nurse Exp: {avgExp:F1} | Head: {busiestDoc}";
}
```

### 3. Set Operations (Req 18)
Comparing data groups using logical set theoretical operations.
```csharp
// c:\...\LR6-7\Data\DataService.cs
public dynamic GetSetOperationsDemo() {
    var heartPatients = _db.Patients.Where(p => p.Illness.Contains("Heart")).Select(p => p.Name);
    var discharged = _db.Patients.Where(p => p.IsDischarged).Select(p => p.Name);

    return new {
        Union = heartPatients.Union(discharged).ToList(),
        Intersect = heartPatients.Intersect(discharged).ToList(),
        Except = heartPatients.Except(discharged).ToList()
    };
}
```
