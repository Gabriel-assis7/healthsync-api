namespace BuildingBlocks.Abstraction.CustomExceptions.Domain;

public class BusinessRuleException(
    string message,
    System.Exception? innerException = null)
    : DomainException(message, "BUSINESS_RULE_VIOLATION", 400, innerException);
