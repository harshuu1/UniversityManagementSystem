using MediatR;
using Interfaces;
using Application.Modules.Campus.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Campus.Handlers
{
    public class UpdateCampusHandler(ICampus context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateCampusCommand, CreationResponseModel<Int32>>
    {
        private readonly ICampus _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCampusCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("Campus", request.Campus.ID.ToString()!);
            var existingForPerms = await _context.GetCampusById(request.Campus.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.Campus, existingForPerms, "Campus");
            var result = await _context.UpdateCampus(request.Campus);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("Campus", request.Campus.ID.ToString()!, existingForPerms, request.Campus);
            }
            return result!;
        }
    }
}
