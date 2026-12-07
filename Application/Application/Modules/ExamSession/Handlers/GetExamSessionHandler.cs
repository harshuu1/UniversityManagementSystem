using MediatR;
using Interfaces;
using Application.Modules.ExamSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamSession.Handlers
{
    public class GetExamSessionHandler(IExamSession context) : IRequestHandler<GetExamSessionQuery, Response>
    {
        private readonly IExamSession _context = context;

        public async Task<Response> Handle(GetExamSessionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamSession(request.Request);
            return result;
        }
    }
}
