using DTOs.ExamResultRecord;
using Entities.Models.ExamResultRecord;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ExamResultRecord.Queries
{
     public sealed record GetAllExamResultRecordsQuery() : IRequest<IEnumerable<ExamResultRecordModel>>;
     public sealed record GetExamResultRecordByIdQuery(Int32 Id) : IRequest<ExamResultRecordModel?>;
     public sealed record GetExamResultRecordQuery(Request Request) : IRequest<Response>;
     public sealed record GetExamResultRecordListProfileQuery(Request Request) : IRequest<Response>;
}
