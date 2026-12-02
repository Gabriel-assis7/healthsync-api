using MassTransit;
using HealthSync.Doctors.Infrastructure.Messaging.Commands;
using HealthSync.Doctors.Infrastructure.Messaging.Services;

namespace HealthSync.Doctors.Infrastructure.Messaging.Consumers;

public class PatientCreatedConsumer(
    IPatientReadModelService patientReadModelService)
    : IConsumer<UpdatePatientOrCreate>
{
    private readonly IPatientReadModelService _patientReadModelService = patientReadModelService;

    public async Task Consume(ConsumeContext<UpdatePatientOrCreate> context)
    {
        var message = context.Message;

        await _patientReadModelService.CreateAsync(message, context.CancellationToken);
    }
}
