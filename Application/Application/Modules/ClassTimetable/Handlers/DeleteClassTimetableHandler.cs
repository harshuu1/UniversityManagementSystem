using MediatR;
using Interfaces;
using Application.Modules.ClassTimetable.Commands;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class DeleteClassTimetableHandler(IClassTimetable context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteClassTimetableCommand, bool>
    {
        private readonly IClassTimetable _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteClassTimetableCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ClassTimetable", request.Id.ToString()!);
            var existingForAudit = await _context.GetClassTimetableById(request.Id);
            var deleted = await _context.DeleteClassTimetable(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ClassTimetable", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ClassTimetable", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
