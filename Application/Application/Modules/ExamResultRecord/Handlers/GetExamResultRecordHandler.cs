using MediatR;
using Interfaces;
using Application.Modules.ExamResultRecord.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamResultRecord.Handlers
{
    public class GetExamResultRecordHandler(IExamResultRecord context) : IRequestHandler<GetExamResultRecordQuery, Response>
    {
        private readonly IExamResultRecord _context = context;

        public async Task<Response> Handle(GetExamResultRecordQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamResultRecord(request.Request);
            return result;
        }
    }
}
