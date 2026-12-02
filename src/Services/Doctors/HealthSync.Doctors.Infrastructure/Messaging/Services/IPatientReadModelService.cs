using HealthSync.Doctors.Infrastructure.Messaging.Commands;

namespace HealthSync.Doctors.Infrastructure.Messaging.Services;

public interface IPatientReadModelService
{
    Task CreateAsync(
        UpdatePatientOrCreate message,
        CancellationToken cancellationToken);

    Task<bool> UpdateAsync(
        UpdatePatientOrCreate message,
        CancellationToken cancellationToken);

    Task<bool> DeactivateAsync(
        Guid patientId,
        CancellationToken cancellationToken);
}
