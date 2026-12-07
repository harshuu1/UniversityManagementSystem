using MediatR;
using Interfaces;
using Application.Modules.DisciplinaryCase.Commands;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class DeleteDisciplinaryCaseHandler(IDisciplinaryCase context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteDisciplinaryCaseCommand, bool>
    {
        private readonly IDisciplinaryCase _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteDisciplinaryCaseCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("DisciplinaryCase", request.Id.ToString()!);
            var existingForAudit = await _context.GetDisciplinaryCaseById(request.Id);
            var deleted = await _context.DeleteDisciplinaryCase(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("DisciplinaryCase", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("DisciplinaryCase", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
