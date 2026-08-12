using Microsoft.AspNetCore.Authentication;

namespace RestaurantsAPI.Security
{
    public class ApiKeyAuthenticationOptions: AuthenticationSchemeOptions
    {
        public string HeaderName { get; } = "X-API-KEY";
    }
}
