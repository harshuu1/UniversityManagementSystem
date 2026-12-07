using MediatR;
using Interfaces;
using Application.Modules.FacultyMember.Queries;
using Entities.Models.Response;

namespace Application.Modules.FacultyMember.Handlers
{
    public class GetFacultyMemberListProfileHandler(IFacultyMember context) : IRequestHandler<GetFacultyMemberListProfileQuery, Response>
    {
        private readonly IFacultyMember _context = context;

        public async Task<Response> Handle(GetFacultyMemberListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFacultyMember_FacultyMemberListProfile(request.Request);
            return result;
        }
    }
}
