namespace HealthSync.Appointments.Application.Contracts;

public sealed record AppointmentUpdated(Guid AppointmentId, Guid PatientId, Guid DoctorId, DateTimeOffset StartAt, DateTimeOffset EndAt)
{
    public int AggregateVersion { get; init; } = 1;
}
