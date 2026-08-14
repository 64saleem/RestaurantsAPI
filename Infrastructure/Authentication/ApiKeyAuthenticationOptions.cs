using Microsoft.AspNetCore.Authentication;

namespace Infrastructure.Authentication
{
    public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
    {
        public string HeaderName { get; } = "X-API-KEY";
    }
}
