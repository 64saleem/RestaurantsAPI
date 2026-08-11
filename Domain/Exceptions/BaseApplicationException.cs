using System.Net;


namespace Domain.Exceptions
{
    public abstract class BaseApplicationException(string message , HttpStatusCode statusCode = HttpStatusCode.InternalServerError) : Exception(message)
    {
        public HttpStatusCode StatusCode { get; } = statusCode;
    }
}
