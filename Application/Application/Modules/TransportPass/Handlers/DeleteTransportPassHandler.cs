using MediatR;
using Interfaces;
using Application.Modules.TransportPass.Commands;

namespace Application.Modules.TransportPass.Handlers
{
    public class DeleteTransportPassHandler(ITransportPass context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteTransportPassCommand, bool>
    {
        private readonly ITransportPass _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteTransportPassCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("TransportPass", request.Id.ToString()!);
            var existingForAudit = await _context.GetTransportPassById(request.Id);
            var deleted = await _context.DeleteTransportPass(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("TransportPass", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("TransportPass", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
