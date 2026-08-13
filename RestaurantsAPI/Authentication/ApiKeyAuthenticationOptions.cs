using Microsoft.AspNetCore.Authentication;

namespace RestaurantsAPI.Authentication
{
    public class ApiKeyAuthenticationOptions: AuthenticationSchemeOptions
    {
        public string HeaderName { get; } = "X-API-KEY";
    }
}
