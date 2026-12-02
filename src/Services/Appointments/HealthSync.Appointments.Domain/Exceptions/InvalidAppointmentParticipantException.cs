using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Appointments.Domain.Exceptions;

public sealed class InvalidAppointmentParticipantException(string participant, System.Exception? innerException = null)
    : DomainException(
        $"Appointment {participant} identifier cannot be empty.",
        "APPOINTMENT_INVALID_PARTICIPANT",
        innerException: innerException);
