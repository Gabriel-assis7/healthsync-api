namespace HealthSync.Doctors.Infrastructure.Messaging.Commands;

public class SetPatient
{
    public Guid PatientId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public bool IsActive { get; set; }
    public int AggregateVersion { get; set; } = 1;
}
