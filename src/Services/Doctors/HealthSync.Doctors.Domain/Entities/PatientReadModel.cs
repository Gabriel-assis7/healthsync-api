namespace HealthSync.Doctors.Domain.Entities;

public sealed class PatientReadModel
{
    public Guid PatientId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public int AggregateVersion { get; private set; } = 1;

    private PatientReadModel() { }

    public PatientReadModel(
        Guid patientId,
        string firstName,
        string lastName,
        string email,
        string phone,
        bool isActive,
        int aggregateVersion = 1)
    {
        PatientId = patientId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        IsActive = isActive;
        AggregateVersion = aggregateVersion;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
