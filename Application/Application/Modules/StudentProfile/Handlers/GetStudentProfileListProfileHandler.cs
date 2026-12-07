using MediatR;
using Interfaces;
using Application.Modules.StudentProfile.Queries;
using Entities.Models.Response;

namespace Application.Modules.StudentProfile.Handlers
{
    public class GetStudentProfileListProfileHandler(IStudentProfile context) : IRequestHandler<GetStudentProfileListProfileQuery, Response>
    {
        private readonly IStudentProfile _context = context;

        public async Task<Response> Handle(GetStudentProfileListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetStudentProfile_StudentProfileListProfile(request.Request);
            return result;
        }
    }
}
