using MediatR;
using Interfaces;
using Entities.Models.HostelBuilding;
using Application.Modules.HostelBuilding.Queries;

namespace Application.Modules.HostelBuilding.Handlers
{
    public class GetAllHostelBuildingsHandler(IHostelBuilding context, IFieldPermission fieldPermission) : IRequestHandler<GetAllHostelBuildingsQuery, IEnumerable<HostelBuildingModel>>
    {
        private readonly IHostelBuilding _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<HostelBuildingModel>> Handle(GetAllHostelBuildingsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllHostelBuilding()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "HostelBuilding");
            return items;
        }
    }
}
