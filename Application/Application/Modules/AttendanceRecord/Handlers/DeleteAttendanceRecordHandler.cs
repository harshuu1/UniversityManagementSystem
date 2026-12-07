using MediatR;
using Interfaces;
using Application.Modules.AttendanceRecord.Commands;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class DeleteAttendanceRecordHandler(IAttendanceRecord context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAttendanceRecordCommand, bool>
    {
        private readonly IAttendanceRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAttendanceRecordCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AttendanceRecord", request.Id.ToString()!);
            var existingForAudit = await _context.GetAttendanceRecordById(request.Id);
            var deleted = await _context.DeleteAttendanceRecord(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AttendanceRecord", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AttendanceRecord", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
