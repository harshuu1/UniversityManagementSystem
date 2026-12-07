using Entities.Models.PredefinedQuery;
using Interfaces;
using MediatR;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;
using Entities.Models.Response;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetAllPredefinedQueryCommandHandler(IPredefinedQueryRepository repository) : IRequestHandler<GetAllPredefinedQuery, Response>
    {
        private readonly IPredefinedQueryRepository _repository = repository;

        public async Task<Response> Handle(GetAllPredefinedQuery request, CancellationToken cancellationToken)
        { 
            var response = await _repository.GetPagedListAsync(request.Request);
            return response;
        }
    }
}
