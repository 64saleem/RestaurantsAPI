
using System.Net;

namespace Domain.Exceptions
{
    public class NotFoundException(string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError) :Exception(message)
    {
       
    }
}
