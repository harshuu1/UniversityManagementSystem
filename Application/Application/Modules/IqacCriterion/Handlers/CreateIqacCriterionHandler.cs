using MediatR;
using Interfaces;
using Application.Modules.IqacCriterion.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.IqacCriterion.Handlers
{
    public class CreateIqacCriterionHandler(IIqacCriterion context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateIqacCriterionCommand, CreationResponseModel<Int32>>
    {
        private readonly IIqacCriterion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateIqacCriterionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.IqacCriterion, "IqacCriterion");
            var result = await _context.CreateIqacCriterion(request.IqacCriterion);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "IqacCriterion", result.Id.ToString()!, request.IqacCriterion.CREATEDBY);
                await _auditLog.LogCreateAsync("IqacCriterion", result.Id.ToString()!, request.IqacCriterion);
            }
            return result!;
        }
    }
}
