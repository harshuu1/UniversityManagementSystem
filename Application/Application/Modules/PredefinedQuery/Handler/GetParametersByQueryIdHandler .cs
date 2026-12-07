using DTOs.Predefiend_Query_Parameter;
using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryParameterQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetParametersByQueryIdHandler(IPredefinedQueryParameter repo) : IRequestHandler<GetParametersByQueryIdQuery, IEnumerable<PredefinedQueryParameterDto>>
    {
        private readonly IPredefinedQueryParameter _repo = repo;

        public async Task<IEnumerable<PredefinedQueryParameterDto>> Handle(
            GetParametersByQueryIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _repo.GetByQueryId(request.QueryId);
        }
    }
}
