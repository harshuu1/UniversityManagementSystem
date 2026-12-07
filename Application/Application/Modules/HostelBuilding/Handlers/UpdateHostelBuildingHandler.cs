using MediatR;
using Interfaces;
using Application.Modules.HostelBuilding.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HostelBuilding.Handlers
{
    public class UpdateHostelBuildingHandler(IHostelBuilding context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateHostelBuildingCommand, CreationResponseModel<Int32>>
    {
        private readonly IHostelBuilding _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHostelBuildingCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("HostelBuilding", request.HostelBuilding.ID.ToString()!);
            var existingForPerms = await _context.GetHostelBuildingById(request.HostelBuilding.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.HostelBuilding, existingForPerms, "HostelBuilding");
            var result = await _context.UpdateHostelBuilding(request.HostelBuilding);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("HostelBuilding", request.HostelBuilding.ID.ToString()!, existingForPerms, request.HostelBuilding);
            }
            return result!;
        }
    }
}
