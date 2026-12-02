namespace HealthSync.Appointments.Application.Features.V1.Appointments.Update;

public sealed record UpdateAppointmentRequest(Guid DoctorId, DateTimeOffset StartAt, DateTimeOffset EndAt);
