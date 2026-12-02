using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Doctors.Domain.Exceptions;

public sealed class InvalidDoctorNameException(
    string parameterName,
    System.Exception? innerException = null)
    : DomainException(
        $"Doctor name '{parameterName}' must contain between 1 and 100 characters.",
        "DOCTOR_INVALID_NAME",
        innerException: innerException);
