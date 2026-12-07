using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetAllQueryTypesHandler(IQueryType repo) : IRequestHandler<GetAllQueryTypesQuery, IEnumerable<QueryTypeModel>>
    {
        private readonly IQueryType _repo = repo;

        public async Task<IEnumerable<QueryTypeModel>> Handle(GetAllQueryTypesQuery request, CancellationToken cancellationToken)
        {
            var queryTypes = await _repo.GetAllAsync();

            // Apply additional business logic if requested
            if (request.IncludeDefaultOnly)
            {
                queryTypes = queryTypes.Where(q => (q.Name ?? string.Empty).Contains("Default"));
            }

            return queryTypes;
        }
    }
}
