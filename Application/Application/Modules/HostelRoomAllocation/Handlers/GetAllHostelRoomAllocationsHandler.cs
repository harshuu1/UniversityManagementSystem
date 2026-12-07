using MediatR;
using Interfaces;
using Entities.Models.HostelRoomAllocation;
using Application.Modules.HostelRoomAllocation.Queries;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class GetAllHostelRoomAllocationsHandler(IHostelRoomAllocation context, IFieldPermission fieldPermission) : IRequestHandler<GetAllHostelRoomAllocationsQuery, IEnumerable<HostelRoomAllocationModel>>
    {
        private readonly IHostelRoomAllocation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<HostelRoomAllocationModel>> Handle(GetAllHostelRoomAllocationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllHostelRoomAllocation()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "HostelRoomAllocation");
            return items;
        }
    }
}
