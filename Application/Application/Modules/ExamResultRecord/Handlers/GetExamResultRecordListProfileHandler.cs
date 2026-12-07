using MediatR;
using Interfaces;
using Application.Modules.ExamResultRecord.Queries;
using Entities.Models.Response;

namespace Application.Modules.ExamResultRecord.Handlers
{
    public class GetExamResultRecordListProfileHandler(IExamResultRecord context) : IRequestHandler<GetExamResultRecordListProfileQuery, Response>
    {
        private readonly IExamResultRecord _context = context;

        public async Task<Response> Handle(GetExamResultRecordListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetExamResultRecord_ExamResultRecordListProfile(request.Request);
            return result;
        }
    }
}
