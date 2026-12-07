using Entities.Models.Link;
using Interfaces;
using MediatR;
using static Application.Modules.Link.Queries.LinkQueries;

namespace Application.Modules.Link.Handler
{
    public class GetAllLinksHandler(ILink repository) : IRequestHandler<GetAllLinksQuery, List<LinkModel>>
    {
        private readonly ILink _repository = repository;

        public async Task<List<LinkModel>> Handle(GetAllLinksQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
        }
    }
}
