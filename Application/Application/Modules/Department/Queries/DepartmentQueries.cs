using Entities.Models.College;
using DTOs.Department;
using Entities.Models.Department;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Department.Queries
{
     public sealed record GetAllDepartmentsQuery() : IRequest<IEnumerable<DepartmentModel>>;
     public sealed record GetDepartmentByIdQuery(Int32 Id) : IRequest<DepartmentModel?>;
     public sealed record GetDepartmentQuery(Request Request) : IRequest<Response>;
     public sealed record GetCollegeByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<CollegeModel>>;
     public sealed record GetDepartmentListProfileQuery(Request Request) : IRequest<Response>;
}
