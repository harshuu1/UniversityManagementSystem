using MediatR;
using Interfaces;
using Entities.Models.EmployeePayroll;
using Application.Modules.EmployeePayroll.Queries;

namespace Application.Modules.EmployeePayroll.Handlers
{
    public class GetAllEmployeePayrollsHandler(IEmployeePayroll context, IFieldPermission fieldPermission) : IRequestHandler<GetAllEmployeePayrollsQuery, IEnumerable<EmployeePayrollModel>>
    {
        private readonly IEmployeePayroll _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<EmployeePayrollModel>> Handle(GetAllEmployeePayrollsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllEmployeePayroll()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "EmployeePayroll");
            return items;
        }
    }
}
