using AutoMapper;
using Interfaces;
using MediatR;
using Entities.Models.Integration;
using Application.Modules.Integration.Commands;
using DTOs.Integration;

namespace Application.Modules.Integration.Handler
{
    public class UpdateIntegrationHandler : IRequestHandler<UpdateIntegrationCommand, int>
    {
        private readonly IIntegration _repository;
        private readonly IMapper _mapper;

        public UpdateIntegrationHandler(IIntegration repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> Handle(UpdateIntegrationCommand request, CancellationToken cancellationToken)
        {
            var integration = _mapper.Map<IntegrationModel>(request.Integration);

            return await _repository.UpdateIntegration(request.id, integration);
        }

    }
}