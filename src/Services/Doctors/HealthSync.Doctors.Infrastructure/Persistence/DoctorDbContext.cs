using HealthSync.Doctors.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MassTransit;

namespace HealthSync.Doctors.Infrastructure.Persistence;

public sealed class DoctorDbContext(DbContextOptions<DoctorDbContext> options)
    : DbContext(options)
{
    // Patient's read model is used to represent the patient data in a simplified way for the doctors service.
    public DbSet<PatientReadModel> PatientReadModels => Set<PatientReadModel>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorAvailability> DoctorAvailabilities => Set<DoctorAvailability>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DoctorDbContext).Assembly);

        // MassTransit
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.ToTable("doctors");

            entity.HasKey(doctor => doctor.Id);

            entity.Property(doctor => doctor.AggregateVersion)
                .HasDefaultValue(1)
                .IsConcurrencyToken()
                .IsRequired();

            entity.Property(doctor => doctor.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(doctor => doctor.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(doctor => doctor.Email)
                .HasMaxLength(320)
                .IsRequired();

            entity.Property(doctor => doctor.PhoneNumber)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(doctor => doctor.Specialty)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(doctor => doctor.LicenseNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(doctor => doctor.ClinicAddress)
                .HasMaxLength(250)
                .IsRequired();

            entity.Property(doctor => doctor.IsActive)
                .IsRequired();

            entity.HasIndex(doctor => doctor.LicenseNumber)
                .IsUnique();

            entity.HasIndex(doctor => doctor.Email)
                .IsUnique();
        });

        modelBuilder.Entity<DoctorAvailability>(entity =>
        {
            entity.ToTable("doctor_availabilities");
            entity.HasKey(availability => availability.Id);
            entity.Property(availability => availability.AggregateVersion)
                .HasDefaultValue(1)
                .IsConcurrencyToken()
                .IsRequired();
            entity.Property(availability => availability.StartAt).IsRequired();
            entity.Property(availability => availability.EndAt).IsRequired();
            entity.Property(availability => availability.CreatedAt).IsRequired();
            entity.Property(availability => availability.UpdatedAt).IsRequired(false);
            entity.HasIndex(availability => new { availability.DoctorId, availability.StartAt });
            entity.HasOne<Doctor>()
                .WithMany()
                .HasForeignKey(availability => availability.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PatientReadModel>(entity =>
        {
            entity.ToTable("patient_read_models");

            entity.HasKey(patient => patient.PatientId);

            entity.Property(patient => patient.AggregateVersion)
                .HasDefaultValue(1)
                .IsConcurrencyToken()
                .IsRequired();

            entity.Property(patient => patient.PatientId)
                .ValueGeneratedNever();

            entity.Property(patient => patient.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(patient => patient.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(patient => patient.Email)
                .HasMaxLength(320)
                .IsRequired();

            entity.Property(patient => patient.Phone)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(patient => patient.IsActive)
                .IsRequired();
        });
    }
}
