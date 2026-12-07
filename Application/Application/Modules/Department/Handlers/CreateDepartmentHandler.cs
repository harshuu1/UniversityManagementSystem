using MediatR;
using Interfaces;
using Application.Modules.Department.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Department.Handlers
{
    public class CreateDepartmentHandler(IDepartment context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateDepartmentCommand, CreationResponseModel<Int32>>
    {
        private readonly IDepartment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.Department, "Department");
            var result = await _context.CreateDepartment(request.Department);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "Department", result.Id.ToString()!, request.Department.CREATEDBY);
                await _auditLog.LogCreateAsync("Department", result.Id.ToString()!, request.Department);
            }
            return result!;
        }
    }
}
