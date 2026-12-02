namespace HealthSync.Appointments.Application.Features.V1.Appointments.CheckAvailability;

public sealed record CheckAppointmentAvailabilityRequest(
    Guid DoctorId,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    Guid? ExcludedAppointmentId = null);
