namespace HealthSync.Doctors.Application.Features.V1.Doctors.Availability;

public sealed record SetDoctorAvailabilityRequest(Guid DoctorId, DateTimeOffset StartAt, DateTimeOffset EndAt);
