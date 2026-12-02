namespace HealthSync.Appointments.Application.Contracts;

public sealed record AppointmentCreated(Guid AppointmentId, Guid PatientId, Guid DoctorId, DateTimeOffset StartAt, DateTimeOffset EndAt);
