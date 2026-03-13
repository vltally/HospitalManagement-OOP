using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LR4_5.Entities;

namespace LR4_5.Data
{
    /// <summary>
    /// Requirement 6: CRUD Operations implementation.
    /// </summary>
    public class DataService
    {
        private readonly HospitalDbContext _db;

        public DataService()
        {
            _db = new HospitalDbContext();
            _db.Database.EnsureCreated(); // Requirement 5: Code First creation
        }

        // CREATE
        public void AddPatient(Patient p)
        {
            _db.Patients.Add(p);
            _db.SaveChanges();
        }

        public void AddDoctor(Doctor d)
        {
            _db.Doctors.Add(d);
            _db.SaveChanges();
        }

        // READ (Requirement 7: Data Loading)
        public List<Patient> GetAllPatients()
        {
            return _db.Patients
                .Include(p => p.AssignedDoctor)
                .Include(p => p.MedicalCard)
                .Include(p => p.Treatments)
                .ToList();
        }

        public List<Doctor> GetAllDoctors() => _db.Doctors.ToList();

        // UPDATE
        public void UpdatePatient(Patient p)
        {
            _db.Patients.Update(p);
            _db.SaveChanges();
        }

        // DELETE
        public void DeletePatient(int id)
        {
            var p = _db.Patients.Find(id);
            if (p != null)
            {
                _db.Patients.Remove(p);
                _db.SaveChanges();
            }
        }

        public List<Treatment> GetAvailableTreatments() => _db.Treatments.ToList();

        // RESET
        public void ResetDatabase()
        {
            // Close the current context to release the file lock
            _db.Dispose();
            
            // Temporary context to perform reset
            using (var resetDb = new HospitalDbContext())
            {
                resetDb.Database.EnsureDeleted();
                resetDb.Database.EnsureCreated();
            }
            
            // Re-initialize the main database context
            typeof(DataService).GetField("_db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(this, new HospitalDbContext());
        }
    }
}
