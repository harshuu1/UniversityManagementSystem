using MediatR;
using Interfaces;
using Application.Modules.Designation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Designation.Handlers
{
    public class UpdateDesignationHandler(IDesignation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateDesignationCommand, CreationResponseModel<Int32>>
    {
        private readonly IDesignation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateDesignationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("Designation", request.Designation.ID.ToString()!);
            var existingForPerms = await _context.GetDesignationById(request.Designation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.Designation, existingForPerms, "Designation");
            var result = await _context.UpdateDesignation(request.Designation);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("Designation", request.Designation.ID.ToString()!, existingForPerms, request.Designation);
            }
            return result!;
        }
    }
}
