using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class DoctorNotFoundException(Guid doctorId, System.Exception? innerException = null)
    : DomainException(
        $"Doctor '{doctorId}' was not found.",
        "DOCTOR_NOT_FOUND",
        (int)HttpStatusCode.NotFound,
        innerException);
