using System.Security.Cryptography;

namespace RestaurantsAPI.Security
{
    public class AppApiKey
    {
        public string ApiKey { get; set; } = GenerateApiKey("ApiKey");
        public static string GenerateApiKey(string prefix)
        {
            var bytes = new byte[32];
            RandomNumberGenerator.Fill(bytes);
            var secret = Convert.ToBase64String(bytes);
            return $"{prefix}_{secret}";
        }
    }
}
    


