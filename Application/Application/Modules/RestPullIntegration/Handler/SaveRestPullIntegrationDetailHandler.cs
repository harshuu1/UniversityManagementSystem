using AutoMapper;
using Entities.Models.RestPullIntegration;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;



namespace Application.Modules.RestPullIntegration.Handler
{
    public class SaveRestPullIntegrationDetailHandler(IRestPullIntegration _repository,IMapper _mapper): IRequestHandler<SaveRestPullIntegrationDetailCommand, int>
    {     
        public async Task<int> Handle(SaveRestPullIntegrationDetailCommand request, CancellationToken cancellationToken)
        {            
            var detail = request.Detail
            ?? throw new ValidationException("Detail data is required.");

            var detailModel = _mapper.Map<RestPullIntegrationDetailModel>(request.Detail);
            var id = await _repository.Create(detailModel);
            return id;
        }

    }
}
