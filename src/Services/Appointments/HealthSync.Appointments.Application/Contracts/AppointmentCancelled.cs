namespace HealthSync.Appointments.Application.Contracts;

public sealed record AppointmentCancelled(Guid AppointmentId)
{
    public int AggregateVersion { get; init; } = 1;
}
