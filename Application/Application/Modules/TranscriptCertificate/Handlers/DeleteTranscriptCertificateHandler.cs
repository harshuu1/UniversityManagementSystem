using MediatR;
using Interfaces;
using Application.Modules.TranscriptCertificate.Commands;

namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class DeleteTranscriptCertificateHandler(ITranscriptCertificate context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteTranscriptCertificateCommand, bool>
    {
        private readonly ITranscriptCertificate _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteTranscriptCertificateCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("TranscriptCertificate", request.Id.ToString()!);
            var existingForAudit = await _context.GetTranscriptCertificateById(request.Id);
            var deleted = await _context.DeleteTranscriptCertificate(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("TranscriptCertificate", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("TranscriptCertificate", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
