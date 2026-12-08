using BuildingBlocks.Abstraction.Domain.Aggregates;

namespace HealthSync.Patients.Domain.Entities;

public class Patient(string firstName, string middleName, string lastName, DateOnly dateOfBirth, string gender, string email, string cpf, string phoneNumber, string address, string city, string state, string zipCode) : AggregateRoot<Guid>(Guid.NewGuid())
{
    public string FirstName { get; private set; } = firstName;
    public string MiddleName { get; private set; } = middleName;
    public string LastName { get; private set; } = lastName;
    public DateOnly DateOfBirth { get; private set; } = dateOfBirth;
    public string Gender { get; private set; } = gender;
    public string Email { get; private set; } = email;
    public string Cpf { get; private set; } = cpf;
    public string PhoneNumber { get; private set; } = phoneNumber;
    public string Address { get; private set; } = address;
    public string City { get; private set; } = city;
    public string State { get; private set; } = state;
    public string ZipCode { get; private set; } = zipCode;
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }

    public void UpdateDetails(
        string firstName,
        string middleName,
        string lastName,
        DateOnly dateOfBirth,
        string gender,
        string email,
        string cpf,
        string phoneNumber,
        string address,
        string city,
        string state,
        string zipCode)
    {
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        Email = email;
        Cpf = cpf;
        PhoneNumber = phoneNumber;
        Address = address;
        City = city;
        State = state;
        ZipCode = zipCode;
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
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        IncrementAggregateVersion();
    }
}
