using MediatR;
using Interfaces;
using Application.Modules.ScholarshipAward.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ScholarshipAward.Handlers
{
    public class UpdateScholarshipAwardHandler(IScholarshipAward context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateScholarshipAwardCommand, CreationResponseModel<Int32>>
    {
        private readonly IScholarshipAward _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateScholarshipAwardCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ScholarshipAward", request.ScholarshipAward.ID.ToString()!);
            var existingForPerms = await _context.GetScholarshipAwardById(request.ScholarshipAward.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ScholarshipAward, existingForPerms, "ScholarshipAward");
            var result = await _context.UpdateScholarshipAward(request.ScholarshipAward);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ScholarshipAward", request.ScholarshipAward.ID.ToString()!, existingForPerms, request.ScholarshipAward);
            }
            return result!;
        }
    }
}
