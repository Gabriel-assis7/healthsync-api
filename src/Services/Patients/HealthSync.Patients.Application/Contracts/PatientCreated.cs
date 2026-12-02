namespace HealthSync.Patients.Application.Contracts;

public sealed record PatientCreated(
    Guid PatientId,
    string Name,
    string Email,
    string Phone);
