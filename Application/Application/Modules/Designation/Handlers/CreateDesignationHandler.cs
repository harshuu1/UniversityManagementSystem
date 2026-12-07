using MediatR;
using Interfaces;
using Application.Modules.Designation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Designation.Handlers
{
    public class CreateDesignationHandler(IDesignation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateDesignationCommand, CreationResponseModel<Int32>>
    {
        private readonly IDesignation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateDesignationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.Designation, "Designation");
            var result = await _context.CreateDesignation(request.Designation);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "Designation", result.Id.ToString()!, request.Designation.CREATEDBY);
                await _auditLog.LogCreateAsync("Designation", result.Id.ToString()!, request.Designation);
            }
            return result!;
        }
    }
}
