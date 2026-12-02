using HealthSync.Patients.Domain.Entities;

namespace HealthSync.Patients.Application.Contracts;

public sealed record PatientResponse(
    Guid PatientId,
    string FirstName,
    string MiddleName,
    string LastName,
    DateOnly DateOfBirth,
    string Gender,
    string Email,
    string Cpf,
    string PhoneNumber,
    string Address,
    string City,
    string State,
    string ZipCode,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static PatientResponse From(Patient patient) => new(
        patient.Id,
        patient.FirstName,
        patient.MiddleName,
        patient.LastName,
        patient.DateOfBirth,
        patient.Gender,
        patient.Email,
        patient.Cpf,
        patient.PhoneNumber,
        patient.Address,
        patient.City,
        patient.State,
        patient.ZipCode,
        patient.IsActive,
        patient.CreatedAt,
        patient.UpdatedAt);
}
