using MediatR;
using Interfaces;
using Application.Modules.College.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.College.Handlers
{
    public class CreateCollegeHandler(ICollege context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateCollegeCommand, CreationResponseModel<Int32>>
    {
        private readonly ICollege _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateCollegeCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.College, "College");
            var result = await _context.CreateCollege(request.College);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "College", result.Id.ToString()!, request.College.CREATEDBY);
                await _auditLog.LogCreateAsync("College", result.Id.ToString()!, request.College);
            }
            return result!;
        }
    }
}
