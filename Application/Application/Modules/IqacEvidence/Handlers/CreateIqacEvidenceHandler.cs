using MediatR;
using Interfaces;
using Application.Modules.IqacEvidence.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.IqacEvidence.Handlers
{
    public class CreateIqacEvidenceHandler(IIqacEvidence context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateIqacEvidenceCommand, CreationResponseModel<Int32>>
    {
        private readonly IIqacEvidence _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateIqacEvidenceCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.IqacEvidence, "IqacEvidence");
            var result = await _context.CreateIqacEvidence(request.IqacEvidence);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "IqacEvidence", result.Id.ToString()!, request.IqacEvidence.CREATEDBY);
                await _auditLog.LogCreateAsync("IqacEvidence", result.Id.ToString()!, request.IqacEvidence);
            }
            return result!;
        }
    }
}
