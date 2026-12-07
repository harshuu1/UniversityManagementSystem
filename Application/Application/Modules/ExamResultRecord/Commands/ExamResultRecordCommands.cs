using Entities.Models.ExamResultRecord;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ExamResultRecord.CardView;

namespace Application.Modules.ExamResultRecord.Commands
{
     public sealed record CreateExamResultRecordCommand(ExamResultRecordModel ExamResultRecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamResultRecordCommand(ExamResultRecordModel ExamResultRecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteExamResultRecordCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateExamResultRecordFormCommand(ExamResultRecordCardViewProfileDTO examresultrecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamResultRecordFormCommand(ExamResultRecordCardViewProfileDTO examresultrecord) : IRequest<CreationResponseModel<Int32>>;
}
