using HealthSync.Doctors.Domain.Entities;
using HealthSync.Doctors.Infrastructure.Messaging.Commands;
using HealthSync.Doctors.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.Doctors.Infrastructure.Messaging.Services;

public sealed class PatientReadModelService(
    DoctorDbContext context,
    IPublishEndpoint publishEndpoint) : IPatientReadModelService
{
    public async Task<bool> CreateAsync(
        SetPatient message,
        CancellationToken cancellationToken)
    {
        var patient = await context.PatientReadModels
            .FirstOrDefaultAsync(patient => patient.PatientId == message.PatientId, cancellationToken);

        if (patient is null)
        {
            patient = new PatientReadModel(
                message.PatientId,
                message.FirstName,
                message.LastName,
                message.Email,
                message.Phone,
                message.IsActive,
                message.AggregateVersion);
            context.PatientReadModels.Add(patient);
        }
        else if (!Apply(patient, message))
        {
            return false;
        }

        await context.SaveChangesAsync(cancellationToken);
        await publishEndpoint.Publish(
            new PatientReady { PatientId = message.PatientId },
            cancellationToken);

        return true;
    }

    public async Task<bool> UpdateAsync(
        SetPatient message,
        CancellationToken cancellationToken)
    {
        var patient = await context.PatientReadModels
            .FirstOrDefaultAsync(patient => patient.PatientId == message.PatientId, cancellationToken);

        if (patient is null)
        {
            context.PatientReadModels.Add(new PatientReadModel(
                message.PatientId,
                message.FirstName,
                message.LastName,
                message.Email,
                message.Phone,
                message.IsActive,
                message.AggregateVersion));
        }
        else if (!Apply(patient, message))
        {
            return false;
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
            .FirstOrDefaultAsync(patient => patient.PatientId == patientId, cancellationToken);

        if (patient is null)
        {
            context.PatientReadModels.Add(new PatientReadModel(
                patientId,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                false,
                aggregateVersion));
        }
        else
        {
            if (aggregateVersion <= patient.AggregateVersion)
                return false;

            context.Entry(patient).Property(model => model.IsActive).CurrentValue = false;
            context.Entry(patient).Property(model => model.AggregateVersion).CurrentValue = aggregateVersion;
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private bool Apply(PatientReadModel patient, SetPatient message)
    {
        if (message.AggregateVersion <= patient.AggregateVersion)
            return false;

        var entry = context.Entry(patient);
        entry.Property(model => model.FirstName).CurrentValue = message.FirstName;
        entry.Property(model => model.LastName).CurrentValue = message.LastName;
        entry.Property(model => model.Email).CurrentValue = message.Email;
        entry.Property(model => model.Phone).CurrentValue = message.Phone;
        entry.Property(model => model.IsActive).CurrentValue = message.IsActive;
        entry.Property(model => model.AggregateVersion).CurrentValue = message.AggregateVersion;
        return true;
    }
}
