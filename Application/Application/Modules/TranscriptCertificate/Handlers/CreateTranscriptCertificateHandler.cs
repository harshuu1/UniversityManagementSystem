using MediatR;
using Interfaces;
using Application.Modules.TranscriptCertificate.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class CreateTranscriptCertificateHandler(ITranscriptCertificate context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateTranscriptCertificateCommand, CreationResponseModel<Int32>>
    {
        private readonly ITranscriptCertificate _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateTranscriptCertificateCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.TranscriptCertificate, "TranscriptCertificate");
            var result = await _context.CreateTranscriptCertificate(request.TranscriptCertificate);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "TranscriptCertificate", result.Id.ToString()!, request.TranscriptCertificate.CREATEDBY);
                await _auditLog.LogCreateAsync("TranscriptCertificate", result.Id.ToString()!, request.TranscriptCertificate);
            }
            return result!;
        }
    }
}
