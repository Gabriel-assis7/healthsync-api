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
    public async Task CreateAsync(
        UpdatePatientOrCreate message,
        CancellationToken cancellationToken)
    {
        var patient = new PatientReadModel(
            message.PatientId,
            message.FirstName,
            message.LastName,
            message.Email,
            message.Phone,
            message.IsActive);

        context.PatientReadModels.Add(patient);

        await publishEndpoint.Publish(
            new PatientReady { PatientId = message.PatientId },
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        UpdatePatientOrCreate message,
        CancellationToken cancellationToken)
    {
        var patient = await context.PatientReadModels
            .FirstOrDefaultAsync(
                patient => patient.PatientId == message.PatientId,
                cancellationToken);

        if (patient is null)
            return false;

        if (message.FirstName is not null)
            context.Entry(patient).Property(p => p.FirstName).CurrentValue = message.FirstName;

        if (message.LastName is not null)
            context.Entry(patient).Property(p => p.LastName).CurrentValue = message.LastName;

        if (message.Email is not null)
            context.Entry(patient).Property(p => p.Email).CurrentValue = message.Email;

        if (message.Phone is not null)
            context.Entry(patient).Property(p => p.Phone).CurrentValue = message.Phone;

        await publishEndpoint.Publish(
            new PatientReady { PatientId = message.PatientId },
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeactivateAsync(
        Guid patientId,
        CancellationToken cancellationToken)
    {
        var patient = await context.PatientReadModels
            .FirstOrDefaultAsync(
                patient => patient.PatientId == patientId,
                cancellationToken);

        if (patient is null)
            return false;

        patient.Deactivate();
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
