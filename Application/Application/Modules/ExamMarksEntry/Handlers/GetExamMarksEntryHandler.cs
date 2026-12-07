using MediatR;
using Interfaces;
using Application.Modules.ExamMarksEntry.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class GetExamMarksEntryHandler(IExamMarksEntry context) : IRequestHandler<GetExamMarksEntryQuery, Response>
    {
        private readonly IExamMarksEntry _context = context;

        public async Task<Response> Handle(GetExamMarksEntryQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamMarksEntry(request.Request);
            return result;
        }
    }
}
