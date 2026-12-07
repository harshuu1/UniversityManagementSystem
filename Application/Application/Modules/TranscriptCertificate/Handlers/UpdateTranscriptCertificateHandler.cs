using MediatR;
using Interfaces;
using Application.Modules.TranscriptCertificate.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class UpdateTranscriptCertificateHandler(ITranscriptCertificate context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateTranscriptCertificateCommand, CreationResponseModel<Int32>>
    {
        private readonly ITranscriptCertificate _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTranscriptCertificateCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("TranscriptCertificate", request.TranscriptCertificate.ID.ToString()!);
            var existingForPerms = await _context.GetTranscriptCertificateById(request.TranscriptCertificate.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.TranscriptCertificate, existingForPerms, "TranscriptCertificate");
            var result = await _context.UpdateTranscriptCertificate(request.TranscriptCertificate);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("TranscriptCertificate", request.TranscriptCertificate.ID.ToString()!, existingForPerms, request.TranscriptCertificate);
            }
            return result!;
        }
    }
}
