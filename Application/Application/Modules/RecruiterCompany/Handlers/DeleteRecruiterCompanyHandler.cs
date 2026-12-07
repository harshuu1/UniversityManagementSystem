using MediatR;
using Interfaces;
using Application.Modules.RecruiterCompany.Commands;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class DeleteRecruiterCompanyHandler(IRecruiterCompany context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteRecruiterCompanyCommand, bool>
    {
        private readonly IRecruiterCompany _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteRecruiterCompanyCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("RecruiterCompany", request.Id.ToString()!);
            var existingForAudit = await _context.GetRecruiterCompanyById(request.Id);
            var deleted = await _context.DeleteRecruiterCompany(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("RecruiterCompany", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("RecruiterCompany", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
