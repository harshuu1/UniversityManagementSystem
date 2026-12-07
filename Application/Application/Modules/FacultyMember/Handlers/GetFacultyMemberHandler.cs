using MediatR;
using Interfaces;
using Application.Modules.FacultyMember.Queries;
using Entities.Models.Response;

namespace Application.Modules.FacultyMember.Handlers
{
    public class GetFacultyMemberHandler(IFacultyMember context) : IRequestHandler<GetFacultyMemberQuery, Response>
    {
        private readonly IFacultyMember _context = context;

        public async Task<Response> Handle(GetFacultyMemberQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFacultyMember(request.Request);
            return result;
        }
    }
}
