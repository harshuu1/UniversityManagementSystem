using AutoMapper;
using DTOs.Predefiend_Query_Parameter;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryParameterQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetParameterByIdHandler(IPredefinedQueryParameter repo, IMapper mapper)
        : IRequestHandler<GetParameterByIdQuery, PredefinedQueryParameterDto?>
    {
        private readonly IPredefinedQueryParameter _repo = repo;
        private readonly IMapper _mapper = mapper;

        public async Task<PredefinedQueryParameterDto?> Handle(GetParameterByIdQuery request, CancellationToken cancellationToken)
        {
            var model = await _repo.GetById(request.Id);

            if (model == null)
                return null;

            // Map Model → DTO (this removes createddate, modifieddate)
            return _mapper.Map<PredefinedQueryParameterDto>(model);
        }
    }
}
