namespace HealthSync.Doctors.Application.Contracts;

public sealed record DoctorDeleted(Guid DoctorId)
{
    public int AggregateVersion { get; init; } = 1;
}
