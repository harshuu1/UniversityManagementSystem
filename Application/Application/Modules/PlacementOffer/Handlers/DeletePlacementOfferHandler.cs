using MediatR;
using Interfaces;
using Application.Modules.PlacementOffer.Commands;

namespace Application.Modules.PlacementOffer.Handlers
{
    public class DeletePlacementOfferHandler(IPlacementOffer context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePlacementOfferCommand, bool>
    {
        private readonly IPlacementOffer _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePlacementOfferCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PlacementOffer", request.Id.ToString()!);
            var existingForAudit = await _context.GetPlacementOfferById(request.Id);
            var deleted = await _context.DeletePlacementOffer(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PlacementOffer", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PlacementOffer", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
