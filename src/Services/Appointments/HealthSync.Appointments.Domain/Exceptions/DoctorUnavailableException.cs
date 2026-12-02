using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Appointments.Domain.Exceptions;

public sealed class DoctorUnavailableException(Guid doctorId, System.Exception? innerException = null)
    : DomainException(
        $"Doctor '{doctorId}' is unavailable for the requested time.",
        "APPOINTMENT_DOCTOR_UNAVAILABLE",
        (int)HttpStatusCode.Conflict,
        innerException);
