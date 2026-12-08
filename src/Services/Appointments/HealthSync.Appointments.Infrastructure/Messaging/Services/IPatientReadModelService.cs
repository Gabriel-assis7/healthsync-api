namespace HealthSync.Appointments.Infrastructure.Messaging.Services;

public interface IPatientReadModelService
{
    Task<bool> ApplyAsync(
        Guid patientId,
        string firstName,
        string lastName,
        bool isActive,
        int aggregateVersion,
        CancellationToken cancellationToken);

    Task<bool> DeactivateAsync(
        Guid patientId,
        int aggregateVersion,
        CancellationToken cancellationToken);
}
