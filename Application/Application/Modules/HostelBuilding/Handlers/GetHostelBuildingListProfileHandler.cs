using MediatR;
using Interfaces;
using Application.Modules.HostelBuilding.Queries;
using Entities.Models.Response;

namespace Application.Modules.HostelBuilding.Handlers
{
    public class GetHostelBuildingListProfileHandler(IHostelBuilding context) : IRequestHandler<GetHostelBuildingListProfileQuery, Response>
    {
        private readonly IHostelBuilding _context = context;

        public async Task<Response> Handle(GetHostelBuildingListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHostelBuilding_HostelBuildingListProfile(request.Request);
            return result;
        }
    }
}
