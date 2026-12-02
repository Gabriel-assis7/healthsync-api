namespace HealthSync.Doctors.Application.Contracts;

public sealed record DoctorAvailabilityUpdated(Guid DoctorId, Guid AvailabilityId, DateTimeOffset StartAt, DateTimeOffset EndAt);
