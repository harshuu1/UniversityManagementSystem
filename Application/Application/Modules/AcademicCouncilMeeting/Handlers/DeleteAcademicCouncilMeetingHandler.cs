using MediatR;
using Interfaces;
using Application.Modules.AcademicCouncilMeeting.Commands;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class DeleteAcademicCouncilMeetingHandler(IAcademicCouncilMeeting context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAcademicCouncilMeetingCommand, bool>
    {
        private readonly IAcademicCouncilMeeting _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAcademicCouncilMeetingCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AcademicCouncilMeeting", request.Id.ToString()!);
            var existingForAudit = await _context.GetAcademicCouncilMeetingById(request.Id);
            var deleted = await _context.DeleteAcademicCouncilMeeting(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AcademicCouncilMeeting", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AcademicCouncilMeeting", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
