using MediatR;
using Interfaces;
using DTOs.PlacementDrive;
using Application.Modules.PlacementDrive.Queries;
using Entities.Models.PlacementDrive;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class GetPlacementDriveByIdHandler(IPlacementDrive context, IFieldPermission fieldPermission) : IRequestHandler<GetPlacementDriveByIdQuery, PlacementDriveModel?>
    {
        private readonly IPlacementDrive _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PlacementDriveModel?> Handle(GetPlacementDriveByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPlacementDriveById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PlacementDrive");
            return item;
        }
    }
}
