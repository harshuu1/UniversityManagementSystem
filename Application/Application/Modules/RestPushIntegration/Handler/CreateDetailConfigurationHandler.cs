using AutoMapper;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class SaveDetailConfigurationHandler(IRestPushIntegration _repository, IMapper _mapper) : IRequestHandler<SaveDetailConfigurationCommand, int>
    {
        public async Task<int> Handle(SaveDetailConfigurationCommand request, CancellationToken cancellationToken)
        {           
            var integration = request.Detail
           ?? throw new ValidationException("Integration data is required.");

            var detailConfig = _mapper.Map<RestPushIntegrationFrameworkDetailModel>(request.Detail);
            return await _repository.SaveDetailConfiguration(detailConfig);

        }
    }
}
