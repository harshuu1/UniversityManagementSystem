using Interfaces;
using MediatR;
using Entities.Models.Response;
using Entities.Models.Request;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace Application.Modules.PredefinedQuery.Handler
{
    public class GetPredefinedQueryChildrenPagedHandler
        : IRequestHandler<GetPredefinedQueryChildrenPagedQuery, Response>
    {
        private readonly IPredefinedQueryRepository _repository;

        public GetPredefinedQueryChildrenPagedHandler(IPredefinedQueryRepository repository)
        {
            _repository = repository;
        }
        public async Task<Response> Handle(
            GetPredefinedQueryChildrenPagedQuery request,
            CancellationToken cancellationToken)
        {
           // var req = request.Request ?? new Request();
            return await _repository.GetChildrenPagedAsync(request.ParentId);
        }

    }
}
