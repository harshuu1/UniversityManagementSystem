using MediatR;
using Interfaces;
using Application.Modules.Department.Commands;

namespace Application.Modules.Department.Handlers
{
    public class DeleteDepartmentHandler(IDepartment context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteDepartmentCommand, bool>
    {
        private readonly IDepartment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("Department", request.Id.ToString()!);
            var existingForAudit = await _context.GetDepartmentById(request.Id);
            var deleted = await _context.DeleteDepartment(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("Department", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("Department", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
