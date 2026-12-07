using MediatR;
using Interfaces;
using Application.Modules.HostelRoomAllocation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class UpdateHostelRoomAllocationHandler(IHostelRoomAllocation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateHostelRoomAllocationCommand, CreationResponseModel<Int32>>
    {
        private readonly IHostelRoomAllocation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHostelRoomAllocationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("HostelRoomAllocation", request.HostelRoomAllocation.ID.ToString()!);
            var existingForPerms = await _context.GetHostelRoomAllocationById(request.HostelRoomAllocation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.HostelRoomAllocation, existingForPerms, "HostelRoomAllocation");
            var result = await _context.UpdateHostelRoomAllocation(request.HostelRoomAllocation);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("HostelRoomAllocation", request.HostelRoomAllocation.ID.ToString()!, existingForPerms, request.HostelRoomAllocation);
            }
            return result!;
        }
    }
}
