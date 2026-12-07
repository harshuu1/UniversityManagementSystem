using MediatR;
using Interfaces;
using Application.Modules.EmployeePayroll.Queries;
using Entities.Models.Response;

namespace Application.Modules.EmployeePayroll.Handlers
{
    public class GetEmployeePayrollHandler(IEmployeePayroll context) : IRequestHandler<GetEmployeePayrollQuery, Response>
    {
        private readonly IEmployeePayroll _context = context;

        public async Task<Response> Handle(GetEmployeePayrollQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEmployeePayroll(request.Request);
            return result;
        }
    }
}
