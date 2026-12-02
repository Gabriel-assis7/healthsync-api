namespace HealthSync.Doctors.Application.Features.V1.Doctors.Update;

public sealed record UpdateDoctorRequest(
    Guid DoctorId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Specialty,
    string LicenseNumber,
    string ClinicAddress);
