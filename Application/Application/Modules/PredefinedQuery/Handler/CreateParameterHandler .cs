using AutoMapper;
using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class CreateParameterHandler(IPredefinedQueryParameter repo, IMapper mapper) : IRequestHandler<CreateParameterCommand, int>
    {
        private readonly IPredefinedQueryParameter _repo = repo;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateParameterCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.Parameter == null)
                    throw new ValidationException("Parameter payload cannot be null.");

                var dtModel = _mapper.Map<PredefinedQueryParameterModel>(request.Parameter);

                var result = await _repo.Create(dtModel);

                if (result <= 0)
                    throw new InvalidOperationException("Failed to create the predefined query parameter.");

                return result;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while creating the predefined query parameter.", ex);
            }
        }
    }
}
