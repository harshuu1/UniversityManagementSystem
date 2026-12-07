using Entities.Models.FacultyMember;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FacultyMember.CardView;

namespace Application.Modules.FacultyMember.Commands
{
     public sealed record CreateFacultyMemberCommand(FacultyMemberModel FacultyMember) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFacultyMemberCommand(FacultyMemberModel FacultyMember) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFacultyMemberCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFacultyMemberFormCommand(FacultyMemberCardViewProfileDTO facultymember) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFacultyMemberFormCommand(FacultyMemberCardViewProfileDTO facultymember) : IRequest<CreationResponseModel<Int32>>;
}
