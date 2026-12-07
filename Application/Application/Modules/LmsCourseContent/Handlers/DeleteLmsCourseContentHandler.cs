using MediatR;
using Interfaces;
using Application.Modules.LmsCourseContent.Commands;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class DeleteLmsCourseContentHandler(ILmsCourseContent context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteLmsCourseContentCommand, bool>
    {
        private readonly ILmsCourseContent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteLmsCourseContentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("LmsCourseContent", request.Id.ToString()!);
            var existingForAudit = await _context.GetLmsCourseContentById(request.Id);
            var deleted = await _context.DeleteLmsCourseContent(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("LmsCourseContent", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("LmsCourseContent", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
