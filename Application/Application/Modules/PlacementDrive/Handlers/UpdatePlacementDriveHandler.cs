using MediatR;
using Interfaces;
using Application.Modules.PlacementDrive.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class UpdatePlacementDriveHandler(IPlacementDrive context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePlacementDriveCommand, CreationResponseModel<Int32>>
    {
        private readonly IPlacementDrive _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePlacementDriveCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PlacementDrive", request.PlacementDrive.ID.ToString()!);
            var existingForPerms = await _context.GetPlacementDriveById(request.PlacementDrive.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PlacementDrive, existingForPerms, "PlacementDrive");
            var result = await _context.UpdatePlacementDrive(request.PlacementDrive);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PlacementDrive", request.PlacementDrive.ID.ToString()!, existingForPerms, request.PlacementDrive);
            }
            return result!;
        }
    }
}
