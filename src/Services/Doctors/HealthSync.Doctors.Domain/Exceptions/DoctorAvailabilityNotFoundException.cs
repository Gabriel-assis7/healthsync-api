using BuildingBlocks.Abstraction.CustomExceptions.Domain;
using HealthSync.Doctors.Domain.Entities;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class DoctorAvailabilityNotFoundException(Guid availabilityId)
    : EntityNotFoundException(typeof(DoctorAvailability), availabilityId);
