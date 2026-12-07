using Entities.Models.EmployeePayroll;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.EmployeePayroll.CardView;

namespace Application.Modules.EmployeePayroll.Commands
{
     public sealed record CreateEmployeePayrollCommand(EmployeePayrollModel EmployeePayroll) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEmployeePayrollCommand(EmployeePayrollModel EmployeePayroll) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteEmployeePayrollCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateEmployeePayrollFormCommand(EmployeePayrollCardViewProfileDTO employeepayroll) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEmployeePayrollFormCommand(EmployeePayrollCardViewProfileDTO employeepayroll) : IRequest<CreationResponseModel<Int32>>;
}
