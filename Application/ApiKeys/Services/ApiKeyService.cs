using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ApiKeys.Services
{
    public class ApiKeyService(IApiKeyRepository apiKeyRepository, ILogger<ApiKeyService> logger) : IApiKeyService
    {
        public async Task<ApiKey?> GetApiKeyAsync(string key)
        {
            return await apiKeyRepository.GetApiKeyAsync(key);
        }
    }
}
