using BuildingBlocks.Abstraction.CustomExceptions.Domain;

namespace HealthSync.Patients.Domain.Exceptions;

public sealed class InvalidPatientException(string message, Exception? innerException = null)
    : BusinessRuleException(message, innerException);
