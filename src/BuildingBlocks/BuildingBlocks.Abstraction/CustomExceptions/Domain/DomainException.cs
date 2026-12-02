namespace BuildingBlocks.Abstraction.CustomExceptions.Domain;

public class DomainException(
    string message,
    string code = "DOMAIN_ERROR",
    int statusCode = 400,
    System.Exception? innerException = null)
    : CustomException(
        message, code, statusCode, innerException);
