using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.Link.Queries.LinkQueries;

namespace Application.Modules.Link.Handler
{
    public class GetLinksHandler(ILink repository) : IRequestHandler<GetLinksQuery, Response>
    {
        private readonly ILink _repository = repository;

        public async Task<Response> Handle(GetLinksQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
            
        }
    }
}
