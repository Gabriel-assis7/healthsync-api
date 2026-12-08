namespace HealthSync.Appointments.Application.Contracts;

public sealed record AppointmentCompleted(Guid AppointmentId)
{
    public int AggregateVersion { get; init; } = 1;
}
