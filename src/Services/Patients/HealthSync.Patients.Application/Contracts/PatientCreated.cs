namespace HealthSync.Patients.Application.Contracts;

public sealed record PatientCreated(
    Guid PatientId,
    string FirstName,
    string LastName,
    string Email,
    string Phone)
{
    public int AggregateVersion { get; init; } = 1;
    public bool IsActive { get; init; } = true;
}
