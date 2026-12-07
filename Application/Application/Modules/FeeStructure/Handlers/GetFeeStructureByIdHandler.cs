using MediatR;
using Interfaces;
using DTOs.FeeStructure;
using Application.Modules.FeeStructure.Queries;
using Entities.Models.FeeStructure;

namespace Application.Modules.FeeStructure.Handlers
{
    public class GetFeeStructureByIdHandler(IFeeStructure context, IFieldPermission fieldPermission) : IRequestHandler<GetFeeStructureByIdQuery, FeeStructureModel?>
    {
        private readonly IFeeStructure _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FeeStructureModel?> Handle(GetFeeStructureByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFeeStructureById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FeeStructure");
            return item;
        }
    }
}
