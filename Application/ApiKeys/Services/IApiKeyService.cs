using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ApiKeys.Services
{
    public interface IApiKeyService
    {
        Task<ApiKey?> GetApiKeyAsync(string key);
    }
}
