using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Repositories
{
    public interface IApiKeyRepository
    {
        Task<ApiKey?> GetApiKeyAsync(string Key);
        Task<string> CreateAsync(ApiKey apiKey);
    }
}
