using HealthSync.Doctors.Domain.Entities;

namespace HealthSync.Doctors.Application.Contracts;

public sealed record DoctorResponse(
    Guid DoctorId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Specialty,
    string LicenseNumber,
    string ClinicAddress,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static DoctorResponse From(Doctor doctor) => new(
        doctor.Id,
        doctor.FirstName,
        doctor.LastName,
        doctor.Email,
        doctor.PhoneNumber,
        doctor.Specialty,
        doctor.LicenseNumber,
        doctor.ClinicAddress,
        doctor.IsActive,
        doctor.CreatedAt,
        doctor.UpdatedAt);
}
