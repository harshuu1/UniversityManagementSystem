using MediatR;
using Interfaces;
using Application.Modules.StudentAcademicHistory.Queries;
using Entities.Models.Response;

namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class GetStudentAcademicHistoryListProfileHandler(IStudentAcademicHistory context) : IRequestHandler<GetStudentAcademicHistoryListProfileQuery, Response>
    {
        private readonly IStudentAcademicHistory _context = context;

        public async Task<Response> Handle(GetStudentAcademicHistoryListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetStudentAcademicHistory_StudentAcademicHistoryListProfile(request.Request);
            return result;
        }
    }
}
