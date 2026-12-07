using MediatR;
using Interfaces;
using Application.Modules.StudentProfile.Queries;
using Entities.Models.Response;

namespace Application.Modules.StudentProfile.Handlers
{
    public class GetStudentProfileHandler(IStudentProfile context) : IRequestHandler<GetStudentProfileQuery, Response>
    {
        private readonly IStudentProfile _context = context;

        public async Task<Response> Handle(GetStudentProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetStudentProfile(request.Request);
            return result;
        }
    }
}
