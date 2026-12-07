using MediatR;
using Interfaces;
using Application.Modules.StudentAcademicHistory.Queries;
using Entities.Models.Response;

namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class GetStudentAcademicHistoryHandler(IStudentAcademicHistory context) : IRequestHandler<GetStudentAcademicHistoryQuery, Response>
    {
        private readonly IStudentAcademicHistory _context = context;

        public async Task<Response> Handle(GetStudentAcademicHistoryQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetStudentAcademicHistory(request.Request);
            return result;
        }
    }
}
