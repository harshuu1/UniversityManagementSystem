using Entities.Models.Department;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.Department.CardView;

namespace Application.Modules.Department.Commands
{
     public sealed record CreateDepartmentCommand(DepartmentModel Department) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDepartmentCommand(DepartmentModel Department) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteDepartmentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateDepartmentFormCommand(DepartmentCardViewProfileDTO department) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDepartmentFormCommand(DepartmentCardViewProfileDTO department) : IRequest<CreationResponseModel<Int32>>;
}
