using DTOs.ExamMarksEntry;
using Entities.Models.ExamMarksEntry;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ExamMarksEntry.Queries
{
     public sealed record GetAllExamMarksEntrysQuery() : IRequest<IEnumerable<ExamMarksEntryModel>>;
     public sealed record GetExamMarksEntryByIdQuery(Int32 Id) : IRequest<ExamMarksEntryModel?>;
     public sealed record GetExamMarksEntryQuery(Request Request) : IRequest<Response>;
     public sealed record GetExamMarksEntryListProfileQuery(Request Request) : IRequest<Response>;
}
