namespace HealthSync.Appointments.Application.Abstractions;

public interface IAppointmentAvailabilityChecker
{
    Task EnsureDoctorIsAvailableAsync(
        Guid doctorId,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        Guid? excludedAppointmentId = null,
        CancellationToken cancellationToken = default);
}
