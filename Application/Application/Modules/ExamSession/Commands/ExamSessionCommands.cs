using Entities.Models.ExamSession;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ExamSession.CardView;

namespace Application.Modules.ExamSession.Commands
{
     public sealed record CreateExamSessionCommand(ExamSessionModel ExamSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamSessionCommand(ExamSessionModel ExamSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteExamSessionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateExamSessionFormCommand(ExamSessionCardViewProfileDTO examsession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamSessionFormCommand(ExamSessionCardViewProfileDTO examsession) : IRequest<CreationResponseModel<Int32>>;
}
