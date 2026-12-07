using MediatR;
using Interfaces;
using Application.Modules.FeeHead.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeHead.Handlers
{
    public class CreateFeeHeadHandler(IFeeHead context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFeeHeadCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeHead _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFeeHeadCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FeeHead, "FeeHead");
            var result = await _context.CreateFeeHead(request.FeeHead);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FeeHead", result.Id.ToString()!, request.FeeHead.CREATEDBY);
                await _auditLog.LogCreateAsync("FeeHead", result.Id.ToString()!, request.FeeHead);
            }
            return result!;
        }
    }
}
