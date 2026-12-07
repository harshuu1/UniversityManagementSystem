using MediatR;
using Interfaces;
using Application.Modules.EmployeePayroll.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EmployeePayroll.Handlers
{
    public class UpdateEmployeePayrollHandler(IEmployeePayroll context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateEmployeePayrollCommand, CreationResponseModel<Int32>>
    {
        private readonly IEmployeePayroll _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEmployeePayrollCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("EmployeePayroll", request.EmployeePayroll.ID.ToString()!);
            var existingForPerms = await _context.GetEmployeePayrollById(request.EmployeePayroll.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.EmployeePayroll, existingForPerms, "EmployeePayroll");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.EmployeePayroll, "NetSalary", "BasicPay + HraAllowance + DaAllowance - TaxDeduction - PfDeduction", null);
            var result = await _context.UpdateEmployeePayroll(request.EmployeePayroll);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("EmployeePayroll", request.EmployeePayroll.ID.ToString()!, existingForPerms, request.EmployeePayroll);
            }
            return result!;
        }
    }
}
