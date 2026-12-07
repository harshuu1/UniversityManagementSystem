using MediatR;
using Interfaces;
using Application.Modules.IqacCriterion.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.IqacCriterion.Handlers
{
    public class UpdateIqacCriterionHandler(IIqacCriterion context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateIqacCriterionCommand, CreationResponseModel<Int32>>
    {
        private readonly IIqacCriterion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateIqacCriterionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("IqacCriterion", request.IqacCriterion.ID.ToString()!);
            var existingForPerms = await _context.GetIqacCriterionById(request.IqacCriterion.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.IqacCriterion, existingForPerms, "IqacCriterion");
            var result = await _context.UpdateIqacCriterion(request.IqacCriterion);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("IqacCriterion", request.IqacCriterion.ID.ToString()!, existingForPerms, request.IqacCriterion);
            }
            return result!;
        }
    }
}
