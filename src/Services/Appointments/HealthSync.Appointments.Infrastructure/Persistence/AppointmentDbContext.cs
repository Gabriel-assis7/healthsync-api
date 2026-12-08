using HealthSync.Appointments.Domain.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Appointments.Infrastructure.Persistence;

public sealed class AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
    : DbContext(options)
{
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<PatientReadModel> PatientReadModels => Set<PatientReadModel>();
    public DbSet<DoctorReadModel> DoctorReadModels => Set<DoctorReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        var appointment = modelBuilder.Entity<Appointment>();
        appointment.ToTable("appointments");
        appointment.HasKey(entity => entity.Id);
        appointment.Property(entity => entity.AggregateVersion)
            .HasDefaultValue(1)
            .IsConcurrencyToken()
            .IsRequired();
        appointment.Property(entity => entity.PatientId).IsRequired();
        appointment.Property(entity => entity.DoctorId).IsRequired();
        appointment.Property(entity => entity.StartAt).IsRequired();
        appointment.Property(entity => entity.EndAt).IsRequired();
        appointment.Property(entity => entity.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        appointment.HasIndex(entity =>
            new { entity.DoctorId, entity.StartAt, entity.EndAt });

        var patient = modelBuilder.Entity<PatientReadModel>();
        patient.ToTable("patients");
        patient.HasKey(entity => entity.PatientId);
        patient.Property(entity => entity.AggregateVersion)
            .HasDefaultValue(1)
            .IsConcurrencyToken()
            .IsRequired();
        patient.Property(entity => entity.PatientId).IsRequired();
        patient.Property(entity => entity.FirstName)
            .HasMaxLength(100)
            .IsRequired();
        patient.Property(entity => entity.LastName)
            .HasMaxLength(100)
            .IsRequired();
        patient.Property(entity => entity.IsActive)
            .IsRequired();

        var doctor = modelBuilder.Entity<DoctorReadModel>();
        doctor.ToTable("doctors");
        doctor.HasKey(entity => entity.DoctorId);
        doctor.Property(entity => entity.AggregateVersion)
            .HasDefaultValue(1)
            .IsConcurrencyToken()
            .IsRequired();
        doctor.Property(entity => entity.DoctorId).IsRequired();
        doctor.Property(entity => entity.FirstName)
            .HasMaxLength(100)
            .IsRequired();
        doctor.Property(entity => entity.LastName)
            .HasMaxLength(100)
            .IsRequired();
        doctor.Property(entity => entity.Specialty)
            .HasMaxLength(100)
            .IsRequired();
        doctor.Property(entity => entity.IsActive)
            .IsRequired();
    }
}
