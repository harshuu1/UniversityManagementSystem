using MediatR;
using Interfaces;
using Application.Modules.University.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.University.Handlers
{
    public class UpdateUniversityHandler(IUniversity context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateUniversityCommand, CreationResponseModel<Int32>>
    {
        private readonly IUniversity _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateUniversityCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("University", request.University.ID.ToString()!);
            var existingForPerms = await _context.GetUniversityById(request.University.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.University, existingForPerms, "University");
            var result = await _context.UpdateUniversity(request.University);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("University", request.University.ID.ToString()!, existingForPerms, request.University);
            }
            return result!;
        }
    }
}
