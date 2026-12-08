namespace HealthSync.Doctors.Domain.Entities;

public sealed class DoctorAvailability
{
    private DoctorAvailability() { }

    public DoctorAvailability(Guid doctorId, DateTimeOffset startAt, DateTimeOffset endAt)
    {
        Id = Guid.NewGuid();
        DoctorId = doctorId;
        StartAt = startAt;
        EndAt = endAt;
        CreatedAt = DateTime.UtcNow;
    }

    public int AggregateVersion { get; private set; } = 1;
    public Guid Id { get; private set; }
    public Guid DoctorId { get; private set; }
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public void Update(DateTimeOffset startAt, DateTimeOffset endAt)
    {
        StartAt = startAt;
        EndAt = endAt;
        UpdatedAt = DateTime.UtcNow;
        AggregateVersion = checked(AggregateVersion + 1);
    }
}
