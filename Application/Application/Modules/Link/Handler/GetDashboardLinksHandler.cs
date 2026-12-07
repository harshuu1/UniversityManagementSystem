using Entities.Models.Link;
using Interfaces;
using MediatR;
using static Application.Modules.Link.Queries.LinkQueries;

namespace Application.Modules.Link.Handler
{
    public class GetDashboardLinksHandler(ILink repository) : IRequestHandler<GetDashboardLinksQuery, List<LinkModel>>
    {
        private readonly ILink _repository = repository;

        public async Task<List<LinkModel>> Handle(GetDashboardLinksQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetDashboard(request.Id);
        }
    }
}
