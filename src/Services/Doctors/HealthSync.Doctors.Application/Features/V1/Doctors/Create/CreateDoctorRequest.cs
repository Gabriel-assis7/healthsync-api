namespace HealthSync.Doctors.Application.Features.V1.Doctors.Create;

public sealed record CreateDoctorRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Specialty,
    string LicenseNumber,
    string ClinicAddress
);
