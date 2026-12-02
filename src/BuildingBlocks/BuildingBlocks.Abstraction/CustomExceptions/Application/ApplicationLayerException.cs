namespace BuildingBlocks.Abstraction.CustomExceptions.Application;

public class ApplicationLayerException(
    string message,
    string code = "APPLICATION_ERROR",
    int statusCode = 500,
    System.Exception? innerException = null)
    : CustomException(message, code, statusCode, innerException);
