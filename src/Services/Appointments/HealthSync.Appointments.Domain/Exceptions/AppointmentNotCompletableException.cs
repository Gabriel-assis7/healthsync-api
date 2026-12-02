using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Appointments.Domain.Exceptions;

public sealed class AppointmentNotCompletableException(Guid appointmentId)
    : DomainException(
        $"Appointment '{appointmentId}' cannot be completed before its end time.",
        "APPOINTMENT_NOT_COMPLETABLE",
        (int)HttpStatusCode.Conflict);
