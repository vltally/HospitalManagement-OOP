using Microsoft.EntityFrameworkCore;
using LR4_5.Entities;
using LR4_5.Abstractions;

namespace LR4_5.Data
{
    public class HospitalDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<Doctor> Doctors { get; set; } = null!;
        public DbSet<Nurse> Nurses { get; set; } = null!;
        public DbSet<MedicalCard> MedicalCards { get; set; } = null!;
        public DbSet<Treatment> Treatments { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlite("Data Source=hospital_system.db")
                .UseLazyLoadingProxies(); // Requirement 7: Navigation & Loading
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Requirement 8: One-to-One
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.MedicalCard)
                .WithOne(mc => mc.Patient)
                .HasForeignKey<MedicalCard>(mc => mc.PatientId);

            // Requirement 9: One-to-Many
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.ManagedPatients)
                .WithOne(p => p.AssignedDoctor)
                .HasForeignKey(p => p.DoctorId);

            // Requirement 10: Many-to-Many
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Treatments)
                .WithMany(t => t.Recipients);

            // Data Seeding
            modelBuilder.Entity<Treatment>().HasData(
                new Treatment { Id = 1, Name = "Aspirin", Type = "Medication" },
                new Treatment { Id = 2, Name = "Heart Surgery", Type = "Surgery" },
                new Treatment { Id = 3, Name = "Physical Therapy", Type = "Procedure" }
            );
        }
    }
}
