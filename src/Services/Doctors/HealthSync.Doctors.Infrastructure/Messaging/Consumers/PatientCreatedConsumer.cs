using HealthSync.Doctors.Infrastructure.Messaging.Commands;
using HealthSync.Doctors.Infrastructure.Messaging.Services;
using HealthSync.Patients.Application.Contracts;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace HealthSync.Doctors.Infrastructure.Messaging.Consumers;

public sealed class PatientCreatedConsumer(
    ILogger<PatientCreatedConsumer> logger,
    IPatientReadModelService patientReadModelService
) : IConsumer<PatientCreated>
{
    public async Task Consume(ConsumeContext<PatientCreated> context)
    {
        var message = context.Message;
        logger.LogInformation("Received PatientCreated event for patient {PatientId}", message.PatientId);

        if (!await patientReadModelService.CreateAsync(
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
            logger.LogDebug("Ignored stale PatientCreated event for patient {PatientId} at version {AggregateVersion}",
                message.PatientId, message.AggregateVersion);
            return;
        }

        logger.LogInformation("Created patient read model for patient {PatientId} at version {AggregateVersion}",
            message.PatientId, message.AggregateVersion);
    }
}
