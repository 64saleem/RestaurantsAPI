using Application.ApiKeys.Services;
using Azure.Core;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog.Core;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace RestaurantsAPI.Authentication
{
    public class ApiKeyAuthenticationHandler(IOptionsMonitor<ApiKeyAuthenticationOptions> options, ILoggerFactory logger, UrlEncoder urlEncoder,
        IApiKeyService apiKeyService) :AuthenticationHandler<ApiKeyAuthenticationOptions>(options, logger, urlEncoder)
    {
        private string _failureReason = string.Empty;
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            Logger.LogInformation("HandleAuthenticateAsync called");

            if (!Request.Headers.TryGetValue(Options.HeaderName, out var extractedKey))
            {
                _failureReason = "Unauthorized: API Key is missing.";
                return AuthenticateResult.NoResult();
            }

            var apiKey = await apiKeyService.GetApiKeyAsync(extractedKey);

            if (string.IsNullOrEmpty(apiKey?.Key) || apiKey.Key != extractedKey)
            {
                _failureReason = "Invalid API Key.";
                return AuthenticateResult.Fail(_failureReason);
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, apiKey.ClientID),
                new Claim("AuthenticationType", "ApiKey")
            };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }

        protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
        {
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = _failureReason ?? "A valid API key is required",
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.2"
                };
                await Context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
