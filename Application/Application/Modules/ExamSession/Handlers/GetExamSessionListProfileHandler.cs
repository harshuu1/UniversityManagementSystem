using MediatR;
using Interfaces;
using Application.Modules.ExamSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamSession.Handlers
{
    public class GetExamSessionListProfileHandler(IExamSession context) : IRequestHandler<GetExamSessionListProfileQuery, Response>
    {
        private readonly IExamSession _context = context;

        public async Task<Response> Handle(GetExamSessionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamSession_ExamSessionListProfile(request.Request);
            return result;
        }
    }
}
