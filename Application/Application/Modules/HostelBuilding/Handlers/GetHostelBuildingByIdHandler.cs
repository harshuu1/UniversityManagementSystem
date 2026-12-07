using MediatR;
using Interfaces;
using DTOs.HostelBuilding;
using Application.Modules.HostelBuilding.Queries;
using Entities.Models.HostelBuilding;

namespace Application.Modules.HostelBuilding.Handlers
{
    public class GetHostelBuildingByIdHandler(IHostelBuilding context, IFieldPermission fieldPermission) : IRequestHandler<GetHostelBuildingByIdQuery, HostelBuildingModel?>
    {
        private readonly IHostelBuilding _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<HostelBuildingModel?> Handle(GetHostelBuildingByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetHostelBuildingById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "HostelBuilding");
            return item;
        }
    }
}
