using Microsoft.EntityFrameworkCore;
using HospitalAppointments.Mvc.Models;

namespace HospitalAppointments.Mvc.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Column sizes and money precision ----
        modelBuilder.Entity<Doctor>().Property(d => d.Name).HasMaxLength(100);
        modelBuilder.Entity<Doctor>().Property(d => d.Specialization).HasMaxLength(60);
        modelBuilder.Entity<Doctor>().Property(d => d.Fee).HasPrecision(18, 2);

        modelBuilder.Entity<Patient>().Property(p => p.Name).HasMaxLength(100);
        modelBuilder.Entity<Patient>().Property(p => p.Phone).HasMaxLength(10);

        modelBuilder.Entity<Appointment>().Property(a => a.Reason).HasMaxLength(200);
        modelBuilder.Entity<Appointment>().Property(a => a.Fee).HasPrecision(18, 2);

        // ---- Relationships ----
        // Restrict = SQL Server will REFUSE to delete a doctor/patient
        // who still has appointments.
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // ---- No double booking ----
        // A UNIQUE index on TWO columns: the same doctor can't have the same time twice.
        // HasFilter = the rule ignores cancelled appointments (Status 3),
        // so a cancelled slot can be booked again.
        modelBuilder.Entity<Appointment>()
            .HasIndex(a => new { a.DoctorId, a.AppointmentTime })
            .IsUnique()
            .HasFilter("[Status] <> 3");

        // ---- SEED DATA ----
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr. Asha Rao", Specialization = "General Physician", Fee = 500m },
            new Doctor { Id = 2, Name = "Dr. Vikram Mehta", Specialization = "Cardiologist", Fee = 1200m },
            new Doctor { Id = 3, Name = "Dr. Neha Kulkarni", Specialization = "Dermatologist", Fee = 700m },
            new Doctor { Id = 4, Name = "Dr. Rajesh Verma", Specialization = "Orthopedic", Fee = 900m },
            new Doctor { Id = 5, Name = "Dr. Priya Nair", Specialization = "Pediatrician", Fee = 600m }
        );

        modelBuilder.Entity<Patient>().HasData(
            new Patient { Id = 1, Name = "Amit Sharma", Phone = "9800000001", Age = 32 },
            new Patient { Id = 2, Name = "Sneha Patil", Phone = "9800000002", Age = 28 },
            new Patient { Id = 3, Name = "Rohan Joshi", Phone = "9800000003", Age = 40 }
        );
    }
}
