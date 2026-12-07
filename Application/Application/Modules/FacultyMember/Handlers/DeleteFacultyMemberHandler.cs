using MediatR;
using Interfaces;
using Application.Modules.FacultyMember.Commands;

namespace Application.Modules.FacultyMember.Handlers
{
    public class DeleteFacultyMemberHandler(IFacultyMember context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteFacultyMemberCommand, bool>
    {
        private readonly IFacultyMember _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteFacultyMemberCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("FacultyMember", request.Id.ToString()!);
            var existingForAudit = await _context.GetFacultyMemberById(request.Id);
            var deleted = await _context.DeleteFacultyMember(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("FacultyMember", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("FacultyMember", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
