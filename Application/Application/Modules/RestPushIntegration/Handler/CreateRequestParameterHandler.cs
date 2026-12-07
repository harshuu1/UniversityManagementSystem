using AutoMapper;
using Entities.Models.RestPushIntegration;
using Interfaces;
using MediatR;
using SerilogConfig.Exceptions;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class SaveRequestParameterHandler(IRestPushIntegration _repository, IMapper _mapper) : IRequestHandler<SaveRequestParameterCommand, int>
    {
        public async Task<int> Handle(SaveRequestParameterCommand request, CancellationToken cancellationToken)
        {
            var parameter = request.Parameter
               ?? throw new ValidationException(nameof(request.Parameter));

            var RequestParameter = _mapper.Map<RESTPushIntegrationRequestParametersModel>(request.Parameter);

            int savedId = await _repository.SaveRequestParameter(RequestParameter);

            if (savedId <= 0)
                throw new AppException("Failed to save parameter.");

            return savedId;
        }
    }
}
