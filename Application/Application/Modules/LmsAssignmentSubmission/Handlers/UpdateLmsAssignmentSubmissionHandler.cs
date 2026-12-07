using MediatR;
using Interfaces;
using Application.Modules.LmsAssignmentSubmission.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class UpdateLmsAssignmentSubmissionHandler(ILmsAssignmentSubmission context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateLmsAssignmentSubmissionCommand, CreationResponseModel<Int32>>
    {
        private readonly ILmsAssignmentSubmission _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLmsAssignmentSubmissionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("LmsAssignmentSubmission", request.LmsAssignmentSubmission.ID.ToString()!);
            var existingForPerms = await _context.GetLmsAssignmentSubmissionById(request.LmsAssignmentSubmission.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.LmsAssignmentSubmission, existingForPerms, "LmsAssignmentSubmission");
            var result = await _context.UpdateLmsAssignmentSubmission(request.LmsAssignmentSubmission);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("LmsAssignmentSubmission", request.LmsAssignmentSubmission.ID.ToString()!, existingForPerms, request.LmsAssignmentSubmission);
            }
            return result!;
        }
    }
}
