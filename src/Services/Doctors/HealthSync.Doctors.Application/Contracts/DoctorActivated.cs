namespace HealthSync.Doctors.Application.Contracts;

public sealed record DoctorActivated(Guid DoctorId)
{
    public int AggregateVersion { get; init; } = 1;
}
