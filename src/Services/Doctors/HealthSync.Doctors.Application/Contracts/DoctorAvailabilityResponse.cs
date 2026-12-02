using HealthSync.Doctors.Domain.Entities;

namespace HealthSync.Doctors.Application.Contracts;

public sealed record DoctorAvailabilityResponse(
    Guid AvailabilityId,
    Guid DoctorId,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static DoctorAvailabilityResponse From(DoctorAvailability availability) => new(
        availability.Id,
        availability.DoctorId,
        availability.StartAt,
        availability.EndAt,
        availability.CreatedAt,
        availability.UpdatedAt);
}
