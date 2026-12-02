using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class InvalidCrmException(System.Exception? innerException = null)
    : DomainException(
        "CRM license number cannot be empty and must contain at most 50 characters.",
        "DOCTOR_INVALID_CRM",
        innerException: innerException);
