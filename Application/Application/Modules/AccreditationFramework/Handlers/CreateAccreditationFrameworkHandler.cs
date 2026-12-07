using MediatR;
using Interfaces;
using Application.Modules.AccreditationFramework.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class CreateAccreditationFrameworkHandler(IAccreditationFramework context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAccreditationFrameworkCommand, CreationResponseModel<Int32>>
    {
        private readonly IAccreditationFramework _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAccreditationFrameworkCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AccreditationFramework, "AccreditationFramework");
            var result = await _context.CreateAccreditationFramework(request.AccreditationFramework);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AccreditationFramework", result.Id.ToString()!, request.AccreditationFramework.CREATEDBY);
                await _auditLog.LogCreateAsync("AccreditationFramework", result.Id.ToString()!, request.AccreditationFramework);
            }
            return result!;
        }
    }
}
