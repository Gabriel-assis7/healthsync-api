namespace HealthSync.Appointments.Application.Contracts;

public sealed record DoctorCreated(
    Guid DoctorId,
    string FirstName,
    string LastName,
    string Email,
    string Specialty,
    string LicenseNumber,
    string Phone);
