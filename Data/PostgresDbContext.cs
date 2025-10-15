using HospSanV.Models;
using Microsoft.EntityFrameworkCore;

namespace HospSanV.Data;

public class PostgresDbContext : DbContext
{
    public PostgresDbContext(DbContextOptions<PostgresDbContext> options) : base(options)
    {
    }
    
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Mail> Mails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasIndex(p => p.Document)
            .IsUnique();
        
        modelBuilder.Entity<Patient>()
            .HasIndex(p => p.Email)
            .IsUnique();
        
        modelBuilder.Entity<Doctor>()
            .HasIndex(d => d.Document)
            .IsUnique();
        
        modelBuilder.Entity<Doctor>()
            .HasIndex(d => d.Email)
            .IsUnique();
        
        modelBuilder.Entity<Patient>()
            .HasMany(p => p.Appointments)
            .WithOne(a => a.Patient)
            .HasForeignKey(a => a.PatientId);
        
        modelBuilder.Entity<Doctor>()
            .HasMany(d => d.Appointments)
            .WithOne(a => a.Doctor)
            .HasForeignKey(a => a.DoctorId);
        
        modelBuilder.Entity<Appointment>()
            .HasMany(a => a.Mails)
            .WithOne(m => m.Appointment)
            .HasForeignKey(m => m.AppointmentId);
    }
}