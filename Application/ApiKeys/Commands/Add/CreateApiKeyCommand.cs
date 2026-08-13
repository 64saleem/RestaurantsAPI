using MediatR;
using System.Security.Cryptography;

namespace Application.ApiKeys.Commands.Add
{
    public class CreateApiKeyCommand:IRequest<string>
    {
        public string Key { get; set; } = GenerateApiKey("ApiKey");
        public string ClientID { get; set; } = default!;
        public DateTime CreationTime { get; set; } = DateTime.UtcNow;
        private static string GenerateApiKey(string prefix)
        {
            var bytes = new byte[32];
            RandomNumberGenerator.Fill(bytes);
            var secretKey = Convert.ToBase64String(bytes);
            return $"{prefix}_{secretKey}";
        }
    }
}
