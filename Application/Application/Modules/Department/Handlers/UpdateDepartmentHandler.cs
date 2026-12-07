using MediatR;
using Interfaces;
using Application.Modules.Department.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Department.Handlers
{
    public class UpdateDepartmentHandler(IDepartment context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateDepartmentCommand, CreationResponseModel<Int32>>
    {
        private readonly IDepartment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("Department", request.Department.ID.ToString()!);
            var existingForPerms = await _context.GetDepartmentById(request.Department.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.Department, existingForPerms, "Department");
            var result = await _context.UpdateDepartment(request.Department);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("Department", request.Department.ID.ToString()!, existingForPerms, request.Department);
            }
            return result!;
        }
    }
}
