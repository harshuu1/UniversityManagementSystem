using AutoMapper;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class CreateRestPullIntegrationHandler(IRestPullIntegration _repository,IMapper _mapper) : IRequestHandler<CreateRestPullIntegrationCommand, int>
    {

        public async Task<int> Handle(CreateRestPullIntegrationCommand request, CancellationToken cancellationToken)
        {
            var integration = request.Integration
                ?? throw new ValidationException("Integration data is required.");


            if (await IsNameDuplicateAsync(integration.Name!))
            {
                throw new InvalidOperationException($"Integration with name {integration.Name} already exists.");

            }

            if (string.IsNullOrWhiteSpace(integration.Name))
            {
                throw new ValidationException("Name is required.");
            }

            var integrationModel = _mapper.Map<RestPullIntegrationHeaderModel>(integration);
            var validation = await _repository.ValidateApiBasedOnMode(integrationModel, integrationModel.RequestParameters);
            if (!validation.IsValid)
            {
                throw new ValidationException(validation.Message);
            }

            int newId = await _repository.CreateIntegration(integrationModel);
            if (newId <= 0)
            {
                throw new OverflowException("Failed to create integration. Please try again.");
            }

            if (integrationModel.RequestParameters?.Count > 0)
            {
                foreach (var param in integrationModel.RequestParameters)
                {
                    var entity = _mapper.Map<RequestParameter>(param);
                    entity.HeaderID = newId;
                    await _repository.SaveRequestParameter(entity);
                }
            }

            return newId;
        }

        private async Task<bool> IsNameDuplicateAsync(string name)
        {
            var all = await _repository.GetAllIntegrations();
            return all.Any(i => string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}





