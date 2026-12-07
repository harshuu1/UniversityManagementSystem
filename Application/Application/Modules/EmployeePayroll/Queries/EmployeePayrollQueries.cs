using DTOs.EmployeePayroll;
using Entities.Models.EmployeePayroll;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.EmployeePayroll.Queries
{
     public sealed record GetAllEmployeePayrollsQuery() : IRequest<IEnumerable<EmployeePayrollModel>>;
     public sealed record GetEmployeePayrollByIdQuery(Int32 Id) : IRequest<EmployeePayrollModel?>;
     public sealed record GetEmployeePayrollQuery(Request Request) : IRequest<Response>;
     public sealed record GetEmployeePayrollListProfileQuery(Request Request) : IRequest<Response>;
}
