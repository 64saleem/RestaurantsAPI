using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace RestaurantsAPI.Security
{
    public class ApiKeyAuthenticationHandler(IOptionsMonitor<ApiKeyAuthenticationOptions> options, ILoggerFactory logger,UrlEncoder urlEncoder, IConfiguration configuration) :
        AuthenticationHandler<ApiKeyAuthenticationOptions>(options, logger, urlEncoder)
    {
        private string _failureReason=string.Empty;
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            Logger.LogInformation("HandleAuthenticateAsync called");

            if (!Request.Headers.TryGetValue(Options.HeaderName, out var extractedKey))
            {
                _failureReason = "Unauthorized: API Key is missing.";
                return Task.FromResult(AuthenticateResult.Fail(_failureReason));
                //return Task.FromResult(AuthenticateResult.NoResult());
            }

            var apiKey = configuration.GetSection("ApiKey").Value;
            if (string.IsNullOrEmpty(apiKey))
            {
                _failureReason = "API key is not configured on the server.";
                return Task.FromResult(
                    AuthenticateResult.Fail(_failureReason));
            }

            if (apiKey != extractedKey)
            {
                _failureReason = "Invalid API Key.";
                return Task.FromResult(AuthenticateResult.Fail(_failureReason));
            }

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, "apiKeyClient")
            };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }

        protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            // Ensure headers aren't already sent
            if (!Context.Response.HasStarted)
            {
                Context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                Context.Response.ContentType = "application/json";

                var errorMessage = _failureReason ?? "Unauthorized access.";
                var responsePayload = JsonSerializer.Serialize(new { error = errorMessage });

                await Context.Response.WriteAsync(responsePayload);
            }
        }

    }
}
