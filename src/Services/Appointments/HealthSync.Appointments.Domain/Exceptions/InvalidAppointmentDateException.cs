using System.Net;
using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Appointments.Domain.Exceptions;

public sealed class InvalidAppointmentDateException(
    DateTimeOffset startAt,
    DateTimeOffset endAt,
    System.Exception? innerException = null)
    : DomainException(
        $"Appointment date range is invalid: start '{startAt:O}', end '{endAt:O}'.",
        "APPOINTMENT_INVALID_DATE_RANGE",
        (int)HttpStatusCode.BadRequest,
        innerException);
