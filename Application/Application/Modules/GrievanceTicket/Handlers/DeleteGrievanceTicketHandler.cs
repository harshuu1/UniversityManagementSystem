using MediatR;
using Interfaces;
using Application.Modules.GrievanceTicket.Commands;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class DeleteGrievanceTicketHandler(IGrievanceTicket context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteGrievanceTicketCommand, bool>
    {
        private readonly IGrievanceTicket _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteGrievanceTicketCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("GrievanceTicket", request.Id.ToString()!);
            var existingForAudit = await _context.GetGrievanceTicketById(request.Id);
            var deleted = await _context.DeleteGrievanceTicket(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("GrievanceTicket", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("GrievanceTicket", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
