using MediatR;
using Interfaces;
using Entities.Models.FeeHead;
using Application.Modules.FeeHead.Queries;

namespace Application.Modules.FeeHead.Handlers
{
    public class GetAllFeeHeadsHandler(IFeeHead context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFeeHeadsQuery, IEnumerable<FeeHeadModel>>
    {
        private readonly IFeeHead _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FeeHeadModel>> Handle(GetAllFeeHeadsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFeeHead()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FeeHead");
            return items;
        }
    }
}
