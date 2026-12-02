namespace HealthSync.Appointments.Application.Features.V1.Appointments.Create;

public sealed record CreateAppointmentRequest(
    Guid PatientId,
    Guid DoctorId,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt);
