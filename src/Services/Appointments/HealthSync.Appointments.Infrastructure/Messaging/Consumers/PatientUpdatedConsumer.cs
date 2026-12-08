using HealthSync.Appointments.Infrastructure.Messaging.Services;
using HealthSync.Patients.Application.Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HealthSync.Appointments.Infrastructure.Messaging.Consumers;

public sealed class PatientUpdatedConsumer(
    ILogger<PatientUpdatedConsumer> logger,
    IPatientReadModelService patientReadModelService
) : IConsumer<PatientUpdated>
{
    public async Task Consume(ConsumeContext<PatientUpdated> context)
    {
        var message = context.Message;
        logger.LogInformation(
            "Received PatientUpdated event for patient {PatientId} at version {AggregateVersion}",
            message.PatientId,
            message.AggregateVersion);

        if (!await patientReadModelService.ApplyAsync(
                message.PatientId,
                message.FirstName,
                message.LastName,
                message.IsActive,
                message.AggregateVersion,
                context.CancellationToken))
        {
            logger.LogDebug(
                "Ignored stale PatientUpdated event for patient {PatientId} at version {AggregateVersion}",
                message.PatientId,
                message.AggregateVersion);
            return;
        }

        logger.LogInformation("Applied patient read model for patient {PatientId}", message.PatientId);
    }
}
