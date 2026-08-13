using Domain.Entities;
using Infrastructure.Persistence;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ApiKeyRepository(RestaurantDbContext dbcontext) : IApiKeyRepository
    {
        public async Task<string> CreateAsync(ApiKey apiKey)
        {
            dbcontext.ApiKeys.Add(apiKey);
            await dbcontext.SaveChangesAsync();
            return apiKey.Key;
        }
        public async Task<ApiKey?> GetApiKeyAsync(string key)
        {
            var apiKey = await dbcontext.ApiKeys.FirstOrDefaultAsync(a => a.Key == key);
            return apiKey;
        }
    }
}
