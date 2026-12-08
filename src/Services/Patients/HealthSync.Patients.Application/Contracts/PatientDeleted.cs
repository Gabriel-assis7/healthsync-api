namespace HealthSync.Patients.Application.Contracts;

public sealed record PatientDeleted(Guid PatientId)
{
    public int AggregateVersion { get; init; } = 1;
}
