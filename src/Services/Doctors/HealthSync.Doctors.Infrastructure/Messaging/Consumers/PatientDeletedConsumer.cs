using MassTransit;
using HealthSync.Doctors.Infrastructure.Messaging.Commands;
using HealthSync.Doctors.Infrastructure.Messaging.Services;

namespace HealthSync.Doctors.Infrastructure.Messaging.Consumers;

public sealed class PatientDeletedConsumer(
    IPatientReadModelService patientReadModelService)
    : IConsumer<DeletePatient>
{
    private readonly IPatientReadModelService _patientReadModelService = patientReadModelService;

    public async Task Consume(ConsumeContext<DeletePatient> context)
    {
        var message = context.Message;

        if (!await _patientReadModelService.DeactivateAsync(
                message.PatientId,
                context.CancellationToken))
            return;
    }
}
