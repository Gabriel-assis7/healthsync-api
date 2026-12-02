namespace HealthSync.Appointments.Domain.Entities;

public sealed class DoctorReadModel
{
    private DoctorReadModel()
    {
    }

    public Guid DoctorId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Specialty { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public DoctorReadModel(
        Guid doctorId,
        string firstName,
        string lastName,
        string specialty,
        bool isActive)
    {
        DoctorId = doctorId;
        FirstName = firstName;
        LastName = lastName;
        Specialty = specialty;
        IsActive = isActive;
    }
}
