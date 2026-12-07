using MediatR;
using Interfaces;
using Application.Modules.TransportRoute.Commands;

namespace Application.Modules.TransportRoute.Handlers
{
    public class DeleteTransportRouteHandler(ITransportRoute context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteTransportRouteCommand, bool>
    {
        private readonly ITransportRoute _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteTransportRouteCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("TransportRoute", request.Id.ToString()!);
            var existingForAudit = await _context.GetTransportRouteById(request.Id);
            var deleted = await _context.DeleteTransportRoute(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("TransportRoute", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("TransportRoute", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
