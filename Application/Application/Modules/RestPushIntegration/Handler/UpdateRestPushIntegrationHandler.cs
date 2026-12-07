using AutoMapper;
using Entities.Enums;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using SerilogConfig.Exceptions;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class UpdateRestPushIntegrationHandler(
      IRestPushIntegration _repository,
      IMapper _mapper,
      IRecurrenceService _recurrenceService 
  ) : IRequestHandler<UpdateRestPushIntegrationCommand, int>
    {
        public async Task<int> Handle(UpdateRestPushIntegrationCommand request, CancellationToken cancellationToken)
        {
            var integration = request.Integration
                ?? throw new ValidationException("Integration data is required.");

           
            if (string.IsNullOrWhiteSpace(integration.jsonFileName))
            {
                throw new ValidationException("JSON file is required.");

            }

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


            bool isDuplicate = await _repository.IsDuplicateIntegrationName(integration.Name!, integration.ID);
            if (isDuplicate)
                throw new InvalidOperationException($"Integration with name {integration.Name} already exists.");

            var existingIntegration = await _repository.GetIntegrationById(integration.ID)
                ?? throw new KeyNotFoundException($"Integration with ID {integration.ID} not found.");

            if (!string.Equals(existingIntegration.APIURL, integration.APIURL, StringComparison.OrdinalIgnoreCase))
            {
                var hasDetails = await _repository.HasDetailRecords(integration.ID);
                if (hasDetails)
                    throw new AppException("Cannot change API URL because field mappings exist.");
            }

            if (existingIntegration.RequestJsonTemplate != integration.RequestJsonTemplate)
            {
                var hasDetails = await _repository.HasDetailRecords(integration.ID);
                if (hasDetails)
                    throw new AppException("Cannot change response structure because field mappings exist.");
            }

            //  Generate RecurrenceRuleForProcess
            if (integration.StartDate.HasValue)
            {
                if (string.IsNullOrWhiteSpace(integration.RecurrenceRule))
                {
                    throw new ValidationException("Recurrence rule is required.");
                }

                integration.RecurrenceRuleForProcess = _recurrenceService.GenerateRecurrenceRuleForProcess(
                    integration.StartDate,
                    integration.EndDate,
                    integration.RecurrenceRule
                );
            }

            var updateIntegration = _mapper.Map<RestPushIntegrationFrameworkHeaderModel>(integration);
            var updated = await _repository.UpdateIntegration(updateIntegration);
            if (updated == 0)
                throw new KeyNotFoundException($"Integration with ID {integration.ID} not found.");

            return integration.ID;
        }

    }
}