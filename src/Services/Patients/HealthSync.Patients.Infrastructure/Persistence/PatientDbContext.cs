using BuildingBlocks.Abstraction.Domain.Aggregates;
using BuildingBlocks.Abstraction.Events;
using HealthSync.Patients.Domain.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Patients.Infrastructure.Persistence;

public sealed class PatientDbContext(DbContextOptions<PatientDbContext> options)
    : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();

    public IReadOnlyList<IDomainEvent> DequeueUncommittedDomainEvents()
    {
        var aggregates = ChangeTracker.Entries<IAggregateRoot>()
            .Select(entry => entry.Entity)
            .ToList();

        var events = aggregates
            .SelectMany(aggregate => aggregate.DomainEvents)
            .ToList();

        foreach (var aggregate in aggregates)
        {
            aggregate.ClearDomainEvents();
        }

        return events;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("patients");

            entity.HasKey(patient => patient.Id);

            entity.Property(patient => patient.AggregateVersion)
                .HasDefaultValue(1)
                .IsConcurrencyToken()
                .IsRequired();

            entity.Property(patient => patient.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(patient => patient.MiddleName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(patient => patient.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(patient => patient.DateOfBirth)
                .IsRequired();

            entity.Property(patient => patient.IsActive)
                .IsRequired();

            entity.Property(patient => patient.CreatedAt)
                .IsRequired();

            entity.Property(patient => patient.UpdatedAt)
                .IsRequired(false);

            entity.Property(patient => patient.Gender)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(patient => patient.Email)
                .HasMaxLength(320)
                .IsRequired();

            entity.Property(patient => patient.Cpf)
                .HasMaxLength(11)
                .IsRequired(false);

            entity.Property(patient => patient.PhoneNumber)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(patient => patient.Address)
                .HasMaxLength(250)
                .IsRequired();

            entity.Property(patient => patient.City)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(patient => patient.State)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(patient => patient.ZipCode)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(patient => patient.Email)
                .IsUnique();

            entity.HasIndex(patient => patient.Cpf)
                .IsUnique();
        });
    }
}
