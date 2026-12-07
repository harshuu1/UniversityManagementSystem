using Entities.Models.Department;
using Entities.Models.AcademicProgram;
using DTOs.StudentProfile;
using Entities.Models.StudentProfile;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.StudentProfile.Queries
{
     public sealed record GetAllStudentProfilesQuery() : IRequest<IEnumerable<StudentProfileModel>>;
     public sealed record GetStudentProfileByIdQuery(Int32 Id) : IRequest<StudentProfileModel?>;
     public sealed record GetStudentProfileQuery(Request Request) : IRequest<Response>;
     public sealed record GetDepartmentByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<DepartmentModel>>;
     public sealed record GetAcademicProgramByDepartmentIdQuery(Int32 Id) : IRequest<IEnumerable<AcademicProgramModel>>;
     public sealed record GetStudentProfileListProfileQuery(Request Request) : IRequest<Response>;
}
