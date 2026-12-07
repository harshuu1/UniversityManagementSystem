using MediatR;
using Interfaces;
using Application.Modules.ResearchPublication.Commands;

namespace Application.Modules.ResearchPublication.Handlers
{
    public class DeleteResearchPublicationHandler(IResearchPublication context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteResearchPublicationCommand, bool>
    {
        private readonly IResearchPublication _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteResearchPublicationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ResearchPublication", request.Id.ToString()!);
            var existingForAudit = await _context.GetResearchPublicationById(request.Id);
            var deleted = await _context.DeleteResearchPublication(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ResearchPublication", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ResearchPublication", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
