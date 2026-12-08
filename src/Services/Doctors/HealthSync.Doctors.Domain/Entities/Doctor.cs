using BuildingBlocks.Abstraction.Domain.Aggregates;
using HealthSync.Doctors.Domain.Exceptions;

namespace HealthSync.Doctors.Domain.Entities;

public sealed class Doctor(string firstName, string lastName, string email, string phoneNumber, string specialty, string licenseNumber, string clinicAddress, bool isActive, DateTime createdAt, DateTime? updatedAt) : AggregateRoot<Guid>(Guid.NewGuid())
{
    public string FirstName { get; private set; } = firstName;
    public string LastName { get; private set; } = lastName;
    public string Email { get; private set; } = email;
    public string PhoneNumber { get; private set; } = phoneNumber;
    public string Specialty { get; private set; } = specialty;
    public string LicenseNumber { get; private set; } = licenseNumber;
    public string ClinicAddress { get; private set; } = clinicAddress;
    public bool IsActive { get; private set; } = isActive;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public DateTime? UpdatedAt { get; private set; } = updatedAt;

    public void UpdateDetails(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string specialty,
        string licenseNumber,
        string clinicAddress)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        Specialty = specialty;
        LicenseNumber = licenseNumber;
        ClinicAddress = clinicAddress;
        UpdatedAt = DateTime.UtcNow;
        IncrementAggregateVersion();
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
        IncrementAggregateVersion();
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new DoctorAlreadyInactiveException(Id);
        }

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        IncrementAggregateVersion();
    }
}
