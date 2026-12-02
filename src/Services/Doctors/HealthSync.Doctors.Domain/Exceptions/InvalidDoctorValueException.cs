using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class InvalidDoctorValueException(string fieldName, System.Exception? innerException = null)
    : DomainException(
        $"Doctor {fieldName} cannot be empty or exceed its maximum length.",
        "DOCTOR_INVALID_VALUE",
        innerException: innerException);
