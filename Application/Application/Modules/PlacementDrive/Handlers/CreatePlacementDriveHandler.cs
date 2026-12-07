using MediatR;
using Interfaces;
using Application.Modules.PlacementDrive.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class CreatePlacementDriveHandler(IPlacementDrive context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePlacementDriveCommand, CreationResponseModel<Int32>>
    {
        private readonly IPlacementDrive _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePlacementDriveCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PlacementDrive, "PlacementDrive");
            var result = await _context.CreatePlacementDrive(request.PlacementDrive);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PlacementDrive", result.Id.ToString()!, request.PlacementDrive.CREATEDBY);
                await _auditLog.LogCreateAsync("PlacementDrive", result.Id.ToString()!, request.PlacementDrive);
            }
            return result!;
        }
    }
}
