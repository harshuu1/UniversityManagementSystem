using MediatR;
using Interfaces;
using Application.Modules.EmployeePayroll.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EmployeePayroll.Handlers
{
    public class CreateEmployeePayrollHandler(IEmployeePayroll context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateEmployeePayrollCommand, CreationResponseModel<Int32>>
    {
        private readonly IEmployeePayroll _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateEmployeePayrollCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.EmployeePayroll, "EmployeePayroll");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.EmployeePayroll, "NetSalary", "BasicPay + HraAllowance + DaAllowance - TaxDeduction - PfDeduction", null);
            var result = await _context.CreateEmployeePayroll(request.EmployeePayroll);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "EmployeePayroll", result.Id.ToString()!, request.EmployeePayroll.CREATEDBY);
                await _auditLog.LogCreateAsync("EmployeePayroll", result.Id.ToString()!, request.EmployeePayroll);
            }
            return result!;
        }
    }
}
