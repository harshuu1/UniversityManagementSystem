using MediatR;
using Interfaces;
using Application.Modules.IqacEvidence.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.IqacEvidence.Handlers
{
    public class UpdateIqacEvidenceHandler(IIqacEvidence context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateIqacEvidenceCommand, CreationResponseModel<Int32>>
    {
        private readonly IIqacEvidence _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateIqacEvidenceCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("IqacEvidence", request.IqacEvidence.ID.ToString()!);
            var existingForPerms = await _context.GetIqacEvidenceById(request.IqacEvidence.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.IqacEvidence, existingForPerms, "IqacEvidence");
            var result = await _context.UpdateIqacEvidence(request.IqacEvidence);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("IqacEvidence", request.IqacEvidence.ID.ToString()!, existingForPerms, request.IqacEvidence);
            }
            return result!;
        }
    }
}
