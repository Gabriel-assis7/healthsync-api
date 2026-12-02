namespace HealthSync.Patients.Application.Features.V1.Patients.Update;

public sealed record UpdatePatientRequest(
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
    string ZipCode);
