using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Appointments.Domain.Exceptions;

public sealed class AppointmentAlreadyCancelledException(Guid appointmentId, System.Exception? innerException = null)
    : DomainException(
        $"Appointment '{appointmentId}' has already been cancelled.",
        "APPOINTMENT_ALREADY_CANCELLED",
        (int)HttpStatusCode.Conflict,
        innerException);
