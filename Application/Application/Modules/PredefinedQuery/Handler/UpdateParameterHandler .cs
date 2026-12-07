using AutoMapper;
using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class UpdateParameterHandler(IPredefinedQueryParameter repo, IMapper mapper): IRequestHandler<UpdateParameterCommand, bool>
    {
        private readonly IPredefinedQueryParameter _repo = repo;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateParameterCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
                throw new ValidationException("Update parameter request is required.");

            if (request.Parameter == null)
                throw new ValidationException("Parameter details are required for update.");

            var dtModel = _mapper.Map<PredefinedQueryParameterModel>(request.Parameter);

            var updated = await _repo.Update(dtModel);

            if (!updated)
                throw new InvalidOperationException($"Failed to update parameter with ID {dtModel.ID}.");

            return true;
        }
    }
}
