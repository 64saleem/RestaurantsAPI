
using System.Net;

namespace Domain.Exceptions
{
    public class NotFoundException(string message, HttpStatusCode statusCode = HttpStatusCode.NotFound) : BaseApplicationException(message, statusCode)
    {
       
    }
}
