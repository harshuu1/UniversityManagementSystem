using MediatR;
using Interfaces;
using DTOs.HostelRoomAllocation;
using Application.Modules.HostelRoomAllocation.Queries;
using Entities.Models.HostelRoomAllocation;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class GetHostelRoomAllocationByIdHandler(IHostelRoomAllocation context, IFieldPermission fieldPermission) : IRequestHandler<GetHostelRoomAllocationByIdQuery, HostelRoomAllocationModel?>
    {
        private readonly IHostelRoomAllocation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<HostelRoomAllocationModel?> Handle(GetHostelRoomAllocationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetHostelRoomAllocationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "HostelRoomAllocation");
            return item;
        }
    }
}
