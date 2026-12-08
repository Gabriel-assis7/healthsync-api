using HealthSync.Doctors.Infrastructure.Messaging.Services;
using HealthSync.Patients.Application.Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HealthSync.Doctors.Infrastructure.Messaging.Consumers;

public sealed class PatientDeletedConsumer(
    ILogger<PatientDeletedConsumer> logger,
    IPatientReadModelService patientReadModelService
) : IConsumer<PatientDeleted>
{
    public async Task Consume(ConsumeContext<PatientDeleted> context)
    {
        var message = context.Message;
        logger.LogInformation("Received PatientDeleted event for patient {PatientId}", message.PatientId);

        if (!await patientReadModelService.DeactivateAsync(
                message.PatientId,
                message.AggregateVersion,
                context.CancellationToken))
        {
            logger.LogWarning(
                "Ignored stale PatientDeleted event for patient {PatientId} at version {AggregateVersion}",
                message.PatientId,
                message.AggregateVersion);
            return;
        }

        logger.LogInformation("Deactivated patient read model for patient {PatientId} at version {AggregateVersion}",
            message.PatientId, message.AggregateVersion);
    }
}
