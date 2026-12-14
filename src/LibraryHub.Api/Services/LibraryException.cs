namespace LibraryHub.Api.Services;

/// <summary>Порушення бізнес-правил бібліотеки.</summary>
public class LibraryException(string message, int statusCode = StatusCodes.Status400BadRequest) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
