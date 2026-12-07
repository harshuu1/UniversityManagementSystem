using MediatR;
using Interfaces;
using Application.Modules.HostelRoomAllocation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class CreateHostelRoomAllocationHandler(IHostelRoomAllocation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateHostelRoomAllocationCommand, CreationResponseModel<Int32>>
    {
        private readonly IHostelRoomAllocation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateHostelRoomAllocationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.HostelRoomAllocation, "HostelRoomAllocation");
            var result = await _context.CreateHostelRoomAllocation(request.HostelRoomAllocation);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "HostelRoomAllocation", result.Id.ToString()!, request.HostelRoomAllocation.CREATEDBY);
                await _auditLog.LogCreateAsync("HostelRoomAllocation", result.Id.ToString()!, request.HostelRoomAllocation);
            }
            return result!;
        }
    }
}
