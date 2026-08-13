using Domain.Entities;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.ApiKeys.Commands.Add
{
    public class CreateApiKeyCommandHandler(IApiKeyRepository apiKeyRepository, ILogger<CreateApiKeyCommandHandler> logger) :
        IRequestHandler<CreateApiKeyCommand, string>
    {
        public async Task<string> Handle(CreateApiKeyCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Creating API key for ClientID: {ClientID}", request.ClientID);

            var apiKey = new ApiKey
            {
                Key = request.Key,
                ClientID = request.ClientID,
                CreationTime = request.CreationTime
            };

            var key = await apiKeyRepository.CreateAsync(apiKey);
            return key;
        }
    }
}
