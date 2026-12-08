using HealthSync.Appointments.Domain.Entities;
using HealthSync.Appointments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Appointments.Infrastructure.Messaging.Services;

public sealed class PatientReadModelService(AppointmentDbContext context) : IPatientReadModelService
{
    public async Task<bool> ApplyAsync(
        Guid patientId,
        string firstName,
        string lastName,
        bool isActive,
        int aggregateVersion,
        CancellationToken cancellationToken)
    {
        var patient = await context.PatientReadModels
            .FirstOrDefaultAsync(model => model.PatientId == patientId, cancellationToken);

        if (patient is null)
        {
            context.PatientReadModels.Add(new PatientReadModel(
                patientId,
                firstName,
                lastName,
                isActive,
                aggregateVersion));
        }
        else
        {
            if (aggregateVersion <= patient.AggregateVersion)
                return false;

            var entry = context.Entry(patient);
            entry.Property(model => model.FirstName).CurrentValue = firstName;
            entry.Property(model => model.LastName).CurrentValue = lastName;
            entry.Property(model => model.IsActive).CurrentValue = isActive;
            entry.Property(model => model.AggregateVersion).CurrentValue = aggregateVersion;
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeactivateAsync(
        Guid patientId,
        int aggregateVersion,
        CancellationToken cancellationToken)
    {
        var patient = await context.PatientReadModels
            .FirstOrDefaultAsync(model => model.PatientId == patientId, cancellationToken);

        if (patient is null)
        {
            context.PatientReadModels.Add(new PatientReadModel(
                patientId,
                string.Empty,
                string.Empty,
                false,
                aggregateVersion));
        }
        else
        {
            if (aggregateVersion <= patient.AggregateVersion)
                return false;

            var entry = context.Entry(patient);
            entry.Property(model => model.IsActive).CurrentValue = false;
            entry.Property(model => model.AggregateVersion).CurrentValue = aggregateVersion;
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
