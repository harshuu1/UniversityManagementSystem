using MediatR;
using Interfaces;
using Application.Modules.ExamMarksEntry.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class GetExamMarksEntryListProfileHandler(IExamMarksEntry context) : IRequestHandler<GetExamMarksEntryListProfileQuery, Response>
    {
        private readonly IExamMarksEntry _context = context;

        public async Task<Response> Handle(GetExamMarksEntryListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamMarksEntry_ExamMarksEntryListProfile(request.Request);
            return result;
        }
    }
}
