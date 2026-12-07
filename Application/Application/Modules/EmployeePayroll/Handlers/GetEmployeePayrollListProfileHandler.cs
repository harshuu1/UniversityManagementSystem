using MediatR;
using Interfaces;
using Application.Modules.EmployeePayroll.Queries;
using Entities.Models.Response;

namespace Application.Modules.EmployeePayroll.Handlers
{
    public class GetEmployeePayrollListProfileHandler(IEmployeePayroll context) : IRequestHandler<GetEmployeePayrollListProfileQuery, Response>
    {
        private readonly IEmployeePayroll _context = context;

        public async Task<Response> Handle(GetEmployeePayrollListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEmployeePayroll_EmployeePayrollListProfile(request.Request);
            return result;
        }
    }
}
