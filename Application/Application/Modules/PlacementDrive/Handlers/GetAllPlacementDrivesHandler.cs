using MediatR;
using Interfaces;
using Entities.Models.PlacementDrive;
using Application.Modules.PlacementDrive.Queries;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class GetAllPlacementDrivesHandler(IPlacementDrive context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPlacementDrivesQuery, IEnumerable<PlacementDriveModel>>
    {
        private readonly IPlacementDrive _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PlacementDriveModel>> Handle(GetAllPlacementDrivesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPlacementDrive()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PlacementDrive");
            return items;
        }
    }
}
