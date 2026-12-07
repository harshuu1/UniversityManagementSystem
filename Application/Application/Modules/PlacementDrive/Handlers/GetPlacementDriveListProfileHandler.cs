using MediatR;
using Interfaces;
using Application.Modules.PlacementDrive.Queries;
using Entities.Models.Response;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class GetPlacementDriveListProfileHandler(IPlacementDrive context) : IRequestHandler<GetPlacementDriveListProfileQuery, Response>
    {
        private readonly IPlacementDrive _context = context;

        public async Task<Response> Handle(GetPlacementDriveListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPlacementDrive_PlacementDriveListProfile(request.Request);
            return result;
        }
    }
}
