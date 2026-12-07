using MediatR;
using Interfaces;
using Application.Modules.LmsAssignmentSubmission.Commands;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class DeleteLmsAssignmentSubmissionHandler(ILmsAssignmentSubmission context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteLmsAssignmentSubmissionCommand, bool>
    {
        private readonly ILmsAssignmentSubmission _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteLmsAssignmentSubmissionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("LmsAssignmentSubmission", request.Id.ToString()!);
            var existingForAudit = await _context.GetLmsAssignmentSubmissionById(request.Id);
            var deleted = await _context.DeleteLmsAssignmentSubmission(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("LmsAssignmentSubmission", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("LmsAssignmentSubmission", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
