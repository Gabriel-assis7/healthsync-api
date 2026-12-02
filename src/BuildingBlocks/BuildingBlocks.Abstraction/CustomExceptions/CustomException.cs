namespace BuildingBlocks.Abstraction.CustomExceptions;

public abstract class CustomException(
    string message,
    string code,
    int statusCode,
    System.Exception? innerException = null)
    : System.Exception(message, innerException)
{
    public string Code { get; } = code;

    public int StatusCode { get; } = statusCode;
}
