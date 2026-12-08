using HealthSync.Doctors.Infrastructure.Messaging.Commands;

namespace HealthSync.Doctors.Infrastructure.Messaging.Services;

public interface IPatientReadModelService
{
    Task<bool> CreateAsync(SetPatient message, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(SetPatient message, CancellationToken cancellationToken);
    Task<bool> DeactivateAsync(
        Guid patientId,
        int aggregateVersion,
        CancellationToken cancellationToken);
}
