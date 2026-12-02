namespace HealthSync.Doctors.Application.Contracts;

public sealed record DoctorAvailabilitySet(Guid DoctorId, Guid AvailabilityId, DateTimeOffset StartAt, DateTimeOffset EndAt);
