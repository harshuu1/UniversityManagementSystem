using MediatR;
using Interfaces;
using DTOs.FeeHead;
using Application.Modules.FeeHead.Queries;
using Entities.Models.FeeHead;

namespace Application.Modules.FeeHead.Handlers
{
    public class GetFeeHeadByIdHandler(IFeeHead context, IFieldPermission fieldPermission) : IRequestHandler<GetFeeHeadByIdQuery, FeeHeadModel?>
    {
        private readonly IFeeHead _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FeeHeadModel?> Handle(GetFeeHeadByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFeeHeadById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FeeHead");
            return item;
        }
    }
}
