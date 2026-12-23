using System.Net;

namespace KingDeeApi.Exceptions;

public sealed class KingDeeAuthenticationException : KingDeeApiException
{
    public KingDeeAuthenticationException(
        string message,
        HttpStatusCode? statusCode = null,
        string? errorCode = null,
        Exception? innerException = null)
        : base(message, statusCode, errorCode, innerException)
    {
    }
}
