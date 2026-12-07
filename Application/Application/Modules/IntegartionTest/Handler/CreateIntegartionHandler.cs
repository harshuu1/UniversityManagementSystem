using AutoMapper;
using Interfaces;
using MediatR;
using Entities.Models.Integration;
using System.ComponentModel.DataAnnotations;
using Application.Modules.Integration.Commands;
using DTOs.Integration;

namespace Application.Modules.Integration.Handler
{
    public class CreateIntegrationHandler : IRequestHandler<CreateIntegrationCommand, int>
    {
        private readonly IIntegration _repository;
        private readonly IMapper _mapper;

        public CreateIntegrationHandler(IIntegration repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateIntegrationCommand request, CancellationToken cancellationToken)
        {
            var integration = _mapper.Map<IntegrationModel>(request.Integration);

            return await _repository.CreateIntegration(integration);
        }
    }
}