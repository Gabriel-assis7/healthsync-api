using HealthSync.Appointments.Infrastructure.Messaging.Services;
using HealthSync.Patients.Application.Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HealthSync.Appointments.Infrastructure.Messaging.Consumers;

public sealed class PatientCreatedConsumer(
    ILogger<PatientCreatedConsumer> logger,
    IPatientReadModelService patientReadModelService
) : IConsumer<PatientCreated>
{
    public async Task Consume(ConsumeContext<PatientCreated> context)
    {
        var message = context.Message;
        logger.LogInformation(
            "Received PatientCreated event for patient {PatientId} at version {AggregateVersion}",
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
                "Ignored stale PatientCreated event for patient {PatientId} at version {AggregateVersion}",
                message.PatientId,
                message.AggregateVersion);
            return;
        }

        logger.LogInformation("Applied patient read model for patient {PatientId}", message.PatientId);
    }
}
