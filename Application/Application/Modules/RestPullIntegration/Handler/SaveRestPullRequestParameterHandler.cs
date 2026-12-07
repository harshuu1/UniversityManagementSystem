using AutoMapper;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

namespace Application.Modules.RestPullIntegration.Handler
{
    public class SaveRestPullRequestParameterHandler(IRestPullIntegration _repository,IMapper _mapper) : IRequestHandler<SaveRestPullRequestParameterCommand, int>
    {
       
        public async Task<int> Handle(SaveRestPullRequestParameterCommand request,CancellationToken cancellationToken)
        {
            var parameter = request.Parameter
                ?? throw new ValidationException(nameof(request.Parameter));
            var parameterModel = _mapper.Map<RequestParameter>(parameter);
            int savedId = await _repository.SaveRequestParameter(parameterModel);

            if (savedId <= 0)
                throw new NotImplementedException("Failed to save parameter.");
            return savedId;
        }

    }

}
