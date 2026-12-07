using Interfaces;
using MediatR;
using static Application.Modules.Link.Queries.LinkQueries;

namespace Application.Modules.Link.Handler
{
    public class GetLinkUsageHandler(ILink repository) : IRequestHandler<GetLinkUsageQuery, object>
    {
        private readonly ILink _repository = repository;

        public async Task<object> Handle(GetLinkUsageQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetUsage(request.LinkId);
        }
    }
}
