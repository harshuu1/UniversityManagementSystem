using AutoMapper;
using Entities.Enums;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using SerilogConfig.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class UpdateRestPullIntegrationHandler(
      IRestPullIntegration _repository,IMapper _mapper) : IRequestHandler<UpdateRestPullIntegrationCommand, int>
    {
        public async Task<int> Handle(UpdateRestPullIntegrationCommand request, CancellationToken cancellationToken)
        {
            var integration = request.Integration
                ?? throw new ValidationException("Integration data is required.");

            var integrationModel = _mapper.Map<RestPullIntegrationHeaderModel>(integration);


            if (string.IsNullOrWhiteSpace(integration.Name))
                throw new ValidationException("Integration name is required.");


            if (integration.AuthenticationType == AuthenticationType.ApiKey)
            {
                if (string.IsNullOrWhiteSpace(integration.APIKeyName))
                    throw new ValidationException("API Key Name is required.");

                if (string.IsNullOrWhiteSpace(integration.APIKeyValue))
                    throw new ValidationException("API Key Value is required.");
            }

            if (integration.AuthenticationType == AuthenticationType.UserNamePassword)
            {
                if (string.IsNullOrWhiteSpace(integration.LoginAPIURL))
                    throw new ValidationException("Login API URL is required.");

                if (string.IsNullOrWhiteSpace(integration.KeyNameOfUserName))
                    throw new ValidationException("Username key name is required.");

                if (string.IsNullOrWhiteSpace(integration.KeyValueOfUserName))
                    throw new ValidationException("Username value is required.");

                if (string.IsNullOrWhiteSpace(integration.KeyNameOfPassword))
                    throw new ValidationException("Password key name is required.");

                if (string.IsNullOrWhiteSpace(integration.KeyValueOfPassword))
                    throw new ValidationException("Password value is required.");

                if (string.IsNullOrWhiteSpace(integration.TokenKeyNameAfterLogin))
                    throw new ValidationException("Token key name after login is required.");
            }

            if (integration.AuthenticationType == AuthenticationType.OAuth)
            {
                if (string.IsNullOrWhiteSpace(integration.GrantType))
                    throw new ValidationException("Grant type is required.");

                if (string.IsNullOrWhiteSpace(integration.AccessTokenURL))
                    throw new ValidationException("Access token URL is required.");

                if (string.IsNullOrWhiteSpace(integration.ClientID))
                    throw new ValidationException("Client ID is required.");

                if (string.IsNullOrWhiteSpace(integration.ClientSecret))
                    throw new ValidationException("Client secret is required.");

                if (string.IsNullOrWhiteSpace(integration.ClientAuthentication))
                    throw new ValidationException("Client authentication is required.");
            }

            if (integration.AuthenticationType == AuthenticationType.Basic)
            {
                if (string.IsNullOrWhiteSpace(integration.BasicAuthUsername))
                    throw new ValidationException("Basic authentication username is required.");

                if (string.IsNullOrWhiteSpace(integration.BasicAuthPassword))
                    throw new ValidationException("Basic authentication password is required.");
            }


            bool isDuplicate = await IsNameDuplicateAsync(integration.Name, integrationModel.ID);
            if (isDuplicate)
                throw new InvalidOperationException($"Integration with name {integration.Name} already exists.");

            var existingIntegration = await _repository.GetIntegrationById(integrationModel.ID)
                ?? throw new KeyNotFoundException($"Integration with ID {integrationModel.ID} not found.");

            if (!string.Equals(existingIntegration.APIURL, integration.APIURL, StringComparison.OrdinalIgnoreCase))
            {
                var hasDetails = await _repository.HasDetailRecords(integrationModel.ID);
                if (hasDetails)
                    throw new JsonException("Cannot change API URL because field mappings exist.");
            }

            if (existingIntegration.ResponseMode != integration.ResponseMode)
            {
                var hasDetails = await _repository.HasDetailRecords(integrationModel.ID);
                if (hasDetails)
                    throw new JsonException("Cannot change response structure because field mappings exist.");
            }

            //  Check for JSON file changes when in Upload mode
            if (integration.ResponseMode == 0) // Upload mode
            {
                bool jsonFileChanged = false;

                // Check if JSON file name changed
                if (!string.Equals(existingIntegration.jsonFileName, integration.jsonFileName, StringComparison.OrdinalIgnoreCase))
                {
                    jsonFileChanged = true;
                }

                // Check if ResponseTemplate content changed (for uploaded JSON)
                if (!string.Equals(existingIntegration.ResponseTemplate, integration.ResponseTemplate, StringComparison.Ordinal))
                {
                    jsonFileChanged = true;
                }

                // If JSON file changed and there are existing mappings, block it
                if (jsonFileChanged)
                {
                    var hasDetails = await _repository.HasDetailRecords(integrationModel.ID);
                    if (hasDetails)
                        throw new JsonException("Cannot change JSON file because field mappings exist.");
                }
            }

            if (integrationModel.SkipApiValidation != true)
            {
                var validationResult = await _repository.ValidateApiBasedOnMode(integrationModel, integrationModel.RequestParameters);
                if (!validationResult.IsValid)
                    throw new ValidationException(validationResult.Message);
            }

            var updated = await _repository.UpdateIntegration(integrationModel.ID, integrationModel);
            if (updated == 0)
                throw new ValidationException($"Integration with ID {integrationModel.ID} not found.");

            if (integrationModel.RequestParameters != null)
            {

                foreach (var param in integrationModel.RequestParameters)
                {
                    var entity = _mapper.Map<RequestParameter>(param);
                    entity.HeaderID = integrationModel.ID;

                    await _repository.SaveRequestParameter(entity);
                }
            }


            return integrationModel.ID;
        }

        private async Task<bool> IsNameDuplicateAsync(string name, int existingId)
        {
            var all = await _repository.GetAllIntegrations();
            return all.Any(i =>
                string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase) &&
                i.ID != existingId);
        }
    }
}