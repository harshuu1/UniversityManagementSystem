using MediatR;
using Interfaces;
using Application.Modules.AcademicSession.Commands;

namespace Application.Modules.AcademicSession.Handlers
{
    public class DeleteAcademicSessionHandler(IAcademicSession context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAcademicSessionCommand, bool>
    {
        private readonly IAcademicSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAcademicSessionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AcademicSession", request.Id.ToString()!);
            var existingForAudit = await _context.GetAcademicSessionById(request.Id);
            var deleted = await _context.DeleteAcademicSession(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AcademicSession", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AcademicSession", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
