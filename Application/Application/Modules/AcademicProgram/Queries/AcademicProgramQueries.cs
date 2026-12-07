using DTOs.AcademicProgram;
using Entities.Models.AcademicProgram;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AcademicProgram.Queries
{
     public sealed record GetAllAcademicProgramsQuery() : IRequest<IEnumerable<AcademicProgramModel>>;
     public sealed record GetAcademicProgramByIdQuery(Int32 Id) : IRequest<AcademicProgramModel?>;
     public sealed record GetAcademicProgramQuery(Request Request) : IRequest<Response>;
     public sealed record GetAcademicProgramListProfileQuery(Request Request) : IRequest<Response>;
}
