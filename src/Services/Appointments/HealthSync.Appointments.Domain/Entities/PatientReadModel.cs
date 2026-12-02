namespace HealthSync.Appointments.Domain.Entities;

public sealed class PatientReadModel
{
    private PatientReadModel()
    {
    }

    public Guid PatientId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public PatientReadModel(
        Guid patientId,
        string firstName,
        string lastName,
        bool isActive)
    {
        PatientId = patientId;
        FirstName = firstName;
        LastName = lastName;
        IsActive = isActive;
    }
}
