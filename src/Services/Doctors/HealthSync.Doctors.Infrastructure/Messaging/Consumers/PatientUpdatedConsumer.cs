using HealthSync.Doctors.Infrastructure.Messaging.Commands;
using HealthSync.Doctors.Infrastructure.Messaging.Services;
using HealthSync.Patients.Application.Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HealthSync.Doctors.Infrastructure.Messaging.Consumers;

public sealed class PatientUpdatedConsumer(
    ILogger<PatientUpdatedConsumer> logger,
    IPatientReadModelService patientReadModelService
) : IConsumer<PatientUpdated>
{
    public async Task Consume(ConsumeContext<PatientUpdated> context)
    {
        var message = context.Message;
        logger.LogInformation("Received PatientUpdated event for patient {PatientId}", message.PatientId);

        if (!await patientReadModelService.UpdateAsync(
                new SetPatient
                {
                    PatientId = message.PatientId,
                    FirstName = message.FirstName,
                    LastName = message.LastName,
                    Email = message.Email,
                    Phone = message.Phone,
                    IsActive = message.IsActive,
                    AggregateVersion = message.AggregateVersion
                },
                context.CancellationToken))
        {
            logger.LogWarning(
                "Ignored stale PatientUpdated event for patient {PatientId} at version {AggregateVersion}",
                message.PatientId,
                message.AggregateVersion);
            return;
        }

        logger.LogInformation("Updated patient read model for patient {PatientId} at version {AggregateVersion}",
            message.PatientId, message.AggregateVersion);
    }
}
