using MediatR;
using Interfaces;
using Application.Modules.HostelBuilding.Queries;
using Entities.Models.Response;

namespace Application.Modules.HostelBuilding.Handlers
{
    public class GetHostelBuildingHandler(IHostelBuilding context) : IRequestHandler<GetHostelBuildingQuery, Response>
    {
        private readonly IHostelBuilding _context = context;

        public async Task<Response> Handle(GetHostelBuildingQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHostelBuilding(request.Request);
            return result;
        }
    }
}
