using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class DoctorAlreadyInactiveException(Guid doctorId, Exception? innerException = null)
    : DomainException(
        $"Doctor '{doctorId}' is already inactive.",
        "DOCTOR_ALREADY_INACTIVE",
        (int)HttpStatusCode.Conflict,
        innerException);
