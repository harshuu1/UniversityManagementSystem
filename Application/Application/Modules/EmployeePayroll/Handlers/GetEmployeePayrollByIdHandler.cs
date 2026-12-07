using MediatR;
using Interfaces;
using DTOs.EmployeePayroll;
using Application.Modules.EmployeePayroll.Queries;
using Entities.Models.EmployeePayroll;

namespace Application.Modules.EmployeePayroll.Handlers
{
    public class GetEmployeePayrollByIdHandler(IEmployeePayroll context, IFieldPermission fieldPermission) : IRequestHandler<GetEmployeePayrollByIdQuery, EmployeePayrollModel?>
    {
        private readonly IEmployeePayroll _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<EmployeePayrollModel?> Handle(GetEmployeePayrollByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetEmployeePayrollById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "EmployeePayroll");
            return item;
        }
    }
}
