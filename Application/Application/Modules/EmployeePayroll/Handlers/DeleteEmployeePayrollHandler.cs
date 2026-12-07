using MediatR;
using Interfaces;
using Application.Modules.EmployeePayroll.Commands;

namespace Application.Modules.EmployeePayroll.Handlers
{
    public class DeleteEmployeePayrollHandler(IEmployeePayroll context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteEmployeePayrollCommand, bool>
    {
        private readonly IEmployeePayroll _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteEmployeePayrollCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("EmployeePayroll", request.Id.ToString()!);
            var existingForAudit = await _context.GetEmployeePayrollById(request.Id);
            var deleted = await _context.DeleteEmployeePayroll(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("EmployeePayroll", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("EmployeePayroll", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
