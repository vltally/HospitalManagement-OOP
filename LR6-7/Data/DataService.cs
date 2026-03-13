using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LR6_7.Entities;

namespace LR6_7.Data
{
    public class DataService
    {
        private HospitalDbContext _db;

        public DataService()
        {
            _db = new HospitalDbContext();
            _db.Database.EnsureCreated();
        }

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

        public List<Patient> GetAllPatients()
        {
            return _db.Patients
                .Include(p => p.AssignedDoctor)
                .Include(p => p.MedicalCard)
                .Include(p => p.Treatments)
                .ToList();
        }

        public List<Doctor> GetAllDoctors() => _db.Doctors.ToList();

        public void UpdatePatient(Patient p)
        {
            _db.Patients.Update(p);
            _db.SaveChanges();
        }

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

        public void ResetDatabase()
        {
            _db.Dispose();
            using (var resetDb = new HospitalDbContext())
            {
                resetDb.Database.EnsureDeleted();
                resetDb.Database.EnsureCreated();
            }
            _db = new HospitalDbContext();
        }

        // --- Requirements 10-19: LINQ Implementation ---

        // 10. Where & 16. OrderBy (Extension Methods)
        public List<Patient> GetActivePatientsSorted()
        {
            return _db.Patients
                .Where(p => !p.IsDischarged)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // 11. Group & 13. Anonymous Types
        public dynamic GetPatientsByIllness()
        {
            return _db.Patients
                .GroupBy(p => p.Illness)
                .Select(g => new { Illness = g.Key, Count = g.Count() })
                .ToList();
        }

        // 12. Join & 17. Table Joining
        public dynamic GetPatientDoctorPairs()
        {
            return (from p in _db.Patients
                   join d in _db.Doctors on p.DoctorId equals d.Id
                   select new { Patient = p.Name, Doctor = d.Name, d.Specialty })
                   .ToList();
        }

        // 15. Query Methods (Min/Max/Avg) & 19. Aggregates
        public string GetHospitalStats()
        {
            int total = _db.Patients.Count();
            int discharged = _db.Patients.Count(p => p.IsDischarged);
            double avgExp = _db.Nurses.Any() ? _db.Nurses.Average(n => n.ExperienceYears) : 0;
            double totalExp = _db.Nurses.Any() ? _db.Nurses.Sum(n => n.ExperienceYears) : 0;
            
            // Logic for "Max/Min" elements
            var topDoc = _db.Doctors
                .OrderByDescending(d => d.ManagedPatients.Count)
                .Select(d => d.Name)
                .FirstOrDefault() ?? "None";

            var leastBusyDoc = _db.Doctors
                .OrderBy(d => d.ManagedPatients.Count)
                .Select(d => d.Name)
                .FirstOrDefault() ?? "None";

            return $"Total: {total} | Avg Exp: {avgExp:F1} | Sum Exp: {totalExp} | Busiest: {topDoc} | Least Busy: {leastBusyDoc}";
        }

        // 18. Set Operations: Union, Intersect, Except
        public dynamic GetSetOperationsDemo()
        {
            var heartPatients = _db.Patients.Where(p => p.Illness.Contains("Heart")).Select(p => p.Name);
            var dischargedPatients = _db.Patients.Where(p => p.IsDischarged).Select(p => p.Name);

            return new {
                Union = heartPatients.Union(dischargedPatients).ToList(),
                Intersect = heartPatients.Intersect(dischargedPatients).ToList(),
                Difference = heartPatients.Except(dischargedPatients).ToList()
            };
        }
    }
}
