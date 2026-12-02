namespace HealthSync.Doctors.Application.Features.V1.Doctors.Availability;

public sealed record UpdateDoctorAvailabilityRequest(Guid DoctorId, Guid AvailabilityId, DateTimeOffset StartAt, DateTimeOffset EndAt);
