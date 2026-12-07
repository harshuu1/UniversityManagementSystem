using DTOs.FacultyMember;
using Entities.Models.FacultyMember;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FacultyMember.Queries
{
     public sealed record GetAllFacultyMembersQuery() : IRequest<IEnumerable<FacultyMemberModel>>;
     public sealed record GetFacultyMemberByIdQuery(Int32 Id) : IRequest<FacultyMemberModel?>;
     public sealed record GetFacultyMemberQuery(Request Request) : IRequest<Response>;
     public sealed record GetFacultyMemberListProfileQuery(Request Request) : IRequest<Response>;
}
