using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Appointments.Domain.Exceptions;

public sealed class AppointmentAlreadyCompletedException(Guid appointmentId)
    : DomainException(
        $"Appointment '{appointmentId}' has already been completed.",
        "APPOINTMENT_ALREADY_COMPLETED",
        (int)HttpStatusCode.Conflict);
