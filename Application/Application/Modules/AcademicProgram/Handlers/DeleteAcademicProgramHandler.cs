using MediatR;
using Interfaces;
using Application.Modules.AcademicProgram.Commands;

namespace Application.Modules.AcademicProgram.Handlers
{
    public class DeleteAcademicProgramHandler(IAcademicProgram context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAcademicProgramCommand, bool>
    {
        private readonly IAcademicProgram _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAcademicProgramCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AcademicProgram", request.Id.ToString()!);
            var existingForAudit = await _context.GetAcademicProgramById(request.Id);
            var deleted = await _context.DeleteAcademicProgram(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AcademicProgram", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AcademicProgram", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
