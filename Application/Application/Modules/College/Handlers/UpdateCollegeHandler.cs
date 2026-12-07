using MediatR;
using Interfaces;
using Application.Modules.College.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.College.Handlers
{
    public class UpdateCollegeHandler(ICollege context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateCollegeCommand, CreationResponseModel<Int32>>
    {
        private readonly ICollege _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCollegeCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("College", request.College.ID.ToString()!);
            var existingForPerms = await _context.GetCollegeById(request.College.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.College, existingForPerms, "College");
            var result = await _context.UpdateCollege(request.College);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("College", request.College.ID.ToString()!, existingForPerms, request.College);
            }
            return result!;
        }
    }
}
