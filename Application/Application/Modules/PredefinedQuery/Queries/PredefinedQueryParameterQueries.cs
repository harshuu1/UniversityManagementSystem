using DTOs.Predefiend_Query_Parameter;
using Entities.Models.PredefinedQuery;
using MediatR;

namespace Application.Modules.PredefinedQuery.Queries
{
    public class PredefinedQueryParameterQueries
    {
        public sealed record GetAllParametersQuery() : IRequest<IEnumerable<PredefinedQueryParameterModel>>;
        public sealed record GetParametersByQueryIdQuery(int QueryId) : IRequest<IEnumerable<PredefinedQueryParameterDto>>;
        public sealed record GetParameterByIdQuery(int Id) : IRequest<PredefinedQueryParameterDto?>;
    }
}
