using Entities.Models.ExamMarksEntry;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ExamMarksEntry.CardView;

namespace Application.Modules.ExamMarksEntry.Commands
{
     public sealed record CreateExamMarksEntryCommand(ExamMarksEntryModel ExamMarksEntry) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamMarksEntryCommand(ExamMarksEntryModel ExamMarksEntry) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteExamMarksEntryCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateExamMarksEntryFormCommand(ExamMarksEntryCardViewProfileDTO exammarksentry) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamMarksEntryFormCommand(ExamMarksEntryCardViewProfileDTO exammarksentry) : IRequest<CreationResponseModel<Int32>>;
}
