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
    public int AggregateVersion { get; private set; } = 1;

    public PatientReadModel(
        Guid patientId,
        string firstName,
        string lastName,
        bool isActive,
        int aggregateVersion = 1)
    {
        PatientId = patientId;
        FirstName = firstName;
        LastName = lastName;
        IsActive = isActive;
        AggregateVersion = aggregateVersion;
    }
}
