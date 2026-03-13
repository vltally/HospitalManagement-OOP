using Microsoft.EntityFrameworkCore;
using LR6_7.Entities;

namespace LR6_7.Data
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
                .UseSqlite("Data Source=hospital_system_v2.db")
                .UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.MedicalCard)
                .WithOne(mc => mc.Patient)
                .HasForeignKey<MedicalCard>(mc => mc.PatientId);

            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.ManagedPatients)
                .WithOne(p => p.AssignedDoctor)
                .HasForeignKey(p => p.DoctorId);

            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Treatments)
                .WithMany(t => t.Recipients);

            modelBuilder.Entity<Treatment>().HasData(
                new Treatment { Id = 1, Name = "Aspirin", Type = "Medication" },
                new Treatment { Id = 2, Name = "Heart Surgery", Type = "Surgery" },
                new Treatment { Id = 3, Name = "Physical Therapy", Type = "Procedure" }
            );
        }
    }
}
