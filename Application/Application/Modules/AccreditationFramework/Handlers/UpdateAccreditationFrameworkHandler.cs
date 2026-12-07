using MediatR;
using Interfaces;
using Application.Modules.AccreditationFramework.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class UpdateAccreditationFrameworkHandler(IAccreditationFramework context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAccreditationFrameworkCommand, CreationResponseModel<Int32>>
    {
        private readonly IAccreditationFramework _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAccreditationFrameworkCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AccreditationFramework", request.AccreditationFramework.ID.ToString()!);
            var existingForPerms = await _context.GetAccreditationFrameworkById(request.AccreditationFramework.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AccreditationFramework, existingForPerms, "AccreditationFramework");
            var result = await _context.UpdateAccreditationFramework(request.AccreditationFramework);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AccreditationFramework", request.AccreditationFramework.ID.ToString()!, existingForPerms, request.AccreditationFramework);
            }
            return result!;
        }
    }
}
