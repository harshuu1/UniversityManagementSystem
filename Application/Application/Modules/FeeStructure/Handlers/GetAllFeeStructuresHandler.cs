using MediatR;
using Interfaces;
using Entities.Models.FeeStructure;
using Application.Modules.FeeStructure.Queries;

namespace Application.Modules.FeeStructure.Handlers
{
    public class GetAllFeeStructuresHandler(IFeeStructure context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFeeStructuresQuery, IEnumerable<FeeStructureModel>>
    {
        private readonly IFeeStructure _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FeeStructureModel>> Handle(GetAllFeeStructuresQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFeeStructure()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FeeStructure");
            return items;
        }
    }
}
