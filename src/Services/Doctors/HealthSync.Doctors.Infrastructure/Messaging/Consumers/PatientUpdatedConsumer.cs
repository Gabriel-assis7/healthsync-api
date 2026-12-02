using MassTransit;
using HealthSync.Doctors.Infrastructure.Messaging.Commands;
using HealthSync.Doctors.Infrastructure.Messaging.Services;

namespace HealthSync.Doctors.Infrastructure.Messaging.Consumers;

public sealed class PatientUpdatedConsumer(
    IPatientReadModelService patientReadModelService)
    : IConsumer<UpdatePatientOrCreate>
{
    private readonly IPatientReadModelService _patientReadModelService = patientReadModelService;

    public async Task Consume(ConsumeContext<UpdatePatientOrCreate> context)
    {
        var message = context.Message;

        if (!await _patientReadModelService.UpdateAsync(message, context.CancellationToken))
            return;
    }
}
