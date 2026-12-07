using MediatR;
using Interfaces;
using Application.Modules.Curriculum.Commands;

namespace Application.Modules.Curriculum.Handlers
{
    public class DeleteCurriculumHandler(ICurriculum context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteCurriculumCommand, bool>
    {
        private readonly ICurriculum _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteCurriculumCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("Curriculum", request.Id.ToString()!);
            var existingForAudit = await _context.GetCurriculumById(request.Id);
            var deleted = await _context.DeleteCurriculum(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("Curriculum", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("Curriculum", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
