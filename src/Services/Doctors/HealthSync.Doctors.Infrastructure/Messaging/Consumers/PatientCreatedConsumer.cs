using Microsoft.Extensions.Logging;

namespace HealthSync.Doctors.Infrastructure.Messaging.Consumers;

public class PatientCreatedConsumer(
    ILogger<PatientCreatedConsumer> logger)
{
    public void Test()
    {
        logger.LogInformation("test");
    }
}
