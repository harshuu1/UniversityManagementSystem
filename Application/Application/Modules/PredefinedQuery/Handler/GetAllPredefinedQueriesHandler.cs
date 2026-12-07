using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetAllPredefinedQueriesHandler(IPredefinedQueryRepository repository) : IRequestHandler<GetAllPredefinedQueries, IEnumerable<PredefinedQueryModel>>
    {
        private readonly IPredefinedQueryRepository _repository = repository;

        public async Task<IEnumerable<PredefinedQueryModel>> Handle(GetAllPredefinedQueries request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll(request.QueryTypeId);
        }
    }

}
