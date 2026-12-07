using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetPredefinedQueriesForDropdownQueryHandler(IPredefinedQueryRepository repository) : IRequestHandler<GetPredefinedQueriesForDropdownQuery, IEnumerable<PredefinedQueryModel>>
    {
        private readonly IPredefinedQueryRepository _repository = repository;

        public async Task<IEnumerable<PredefinedQueryModel>> Handle(
           GetPredefinedQueriesForDropdownQuery request,
           CancellationToken cancellationToken)
        {
            var queries = await _repository.GetPredefinedQueries();

            return queries.Select(q => new PredefinedQueryModel
            {
                Value = q.ID,
                Text = q.Name ?? string.Empty

            });
        }

    }
}
