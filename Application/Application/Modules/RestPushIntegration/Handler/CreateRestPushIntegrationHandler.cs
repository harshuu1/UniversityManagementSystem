using AutoMapper;
using Entities.Enums;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class CreateRestPushIntegrationHandler(IRestPushIntegration _repository, IMapper _mapper) : IRequestHandler<CreateRestPushIntegrationCommand, int>
    {
        public async Task<int> Handle(CreateRestPushIntegrationCommand request, CancellationToken cancellationToken)
        {
            var integrationName = request.Integration.Name!;

            if (string.IsNullOrWhiteSpace(integrationName))
            {
                throw new ValidationException("Name is required.");
            }

            var isDuplicate = await _repository.IsDuplicateIntegrationName(request.Integration.Name!, null);
            if (isDuplicate)
            throw new ValidationException(
            $"Rest Push Integration with name {integrationName} already exists."
            );

            var pushIntegration = _mapper.Map<RestPushIntegrationFrameworkHeaderModel>(request.Integration);

            var newId = await _repository.CreateIntegration(pushIntegration);

            return newId;   
        }
    }
}