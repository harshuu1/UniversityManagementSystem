using MediatR;
using Interfaces;
using Application.Modules.ScholarshipScheme.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class UpdateScholarshipSchemeHandler(IScholarshipScheme context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateScholarshipSchemeCommand, CreationResponseModel<Int32>>
    {
        private readonly IScholarshipScheme _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateScholarshipSchemeCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ScholarshipScheme", request.ScholarshipScheme.ID.ToString()!);
            var existingForPerms = await _context.GetScholarshipSchemeById(request.ScholarshipScheme.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ScholarshipScheme, existingForPerms, "ScholarshipScheme");
            var result = await _context.UpdateScholarshipScheme(request.ScholarshipScheme);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ScholarshipScheme", request.ScholarshipScheme.ID.ToString()!, existingForPerms, request.ScholarshipScheme);
            }
            return result!;
        }
    }
}
