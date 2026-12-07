using MediatR;
using Interfaces;
using Application.Modules.Campus.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Campus.Handlers
{
    public class CreateCampusHandler(ICampus context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateCampusCommand, CreationResponseModel<Int32>>
    {
        private readonly ICampus _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateCampusCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.Campus, "Campus");
            var result = await _context.CreateCampus(request.Campus);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "Campus", result.Id.ToString()!, request.Campus.CREATEDBY);
                await _auditLog.LogCreateAsync("Campus", result.Id.ToString()!, request.Campus);
            }
            return result!;
        }
    }
}
