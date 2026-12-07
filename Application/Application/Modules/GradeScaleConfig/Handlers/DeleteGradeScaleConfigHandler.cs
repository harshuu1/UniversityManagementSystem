using MediatR;
using Interfaces;
using Application.Modules.GradeScaleConfig.Commands;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class DeleteGradeScaleConfigHandler(IGradeScaleConfig context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteGradeScaleConfigCommand, bool>
    {
        private readonly IGradeScaleConfig _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteGradeScaleConfigCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("GradeScaleConfig", request.Id.ToString()!);
            var existingForAudit = await _context.GetGradeScaleConfigById(request.Id);
            var deleted = await _context.DeleteGradeScaleConfig(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("GradeScaleConfig", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("GradeScaleConfig", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
