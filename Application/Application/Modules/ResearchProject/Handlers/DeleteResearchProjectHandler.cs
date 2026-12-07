using MediatR;
using Interfaces;
using Application.Modules.ResearchProject.Commands;

namespace Application.Modules.ResearchProject.Handlers
{
    public class DeleteResearchProjectHandler(IResearchProject context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteResearchProjectCommand, bool>
    {
        private readonly IResearchProject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteResearchProjectCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ResearchProject", request.Id.ToString()!);
            var existingForAudit = await _context.GetResearchProjectById(request.Id);
            var deleted = await _context.DeleteResearchProject(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ResearchProject", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ResearchProject", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
