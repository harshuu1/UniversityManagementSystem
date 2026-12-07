using MediatR;
using Interfaces;
using Application.Modules.PlacementDrive.Queries;
using Entities.Models.Response;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class GetPlacementDriveHandler(IPlacementDrive context) : IRequestHandler<GetPlacementDriveQuery, Response>
    {
        private readonly IPlacementDrive _context = context;

        public async Task<Response> Handle(GetPlacementDriveQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPlacementDrive(request.Request);
            return result;
        }
    }
}
