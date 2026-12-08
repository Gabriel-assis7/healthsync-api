namespace HealthSync.Doctors.Application.Contracts;

public sealed record DoctorCreated(
    Guid DoctorId,
    string FirstName,
    string LastName,
    string Email,
    string Specialty,
    string LicenseNumber,
    string Phone)
{
    public int AggregateVersion { get; init; } = 1;
}
