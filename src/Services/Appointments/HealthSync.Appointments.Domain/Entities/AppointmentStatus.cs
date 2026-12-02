namespace HealthSync.Appointments.Domain.Entities;

public sealed partial class Appointment
{
    public enum AppointmentStatus
    {
        Scheduled,
        Cancelled,
        Completed
    }
}
