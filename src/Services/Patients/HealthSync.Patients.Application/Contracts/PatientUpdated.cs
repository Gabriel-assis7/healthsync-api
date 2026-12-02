namespace HealthSync.Patients.Application.Contracts;

public sealed record PatientUpdated(
    Guid PatientId,
    string FirstName,
    string LastName,
    string Email,
    string Phone);
