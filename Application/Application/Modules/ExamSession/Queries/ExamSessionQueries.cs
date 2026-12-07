using DTOs.ExamSession;
using Entities.Models.ExamSession;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ExamSession.Queries
{
     public sealed record GetAllExamSessionsQuery() : IRequest<IEnumerable<ExamSessionModel>>;
     public sealed record GetExamSessionByIdQuery(Int32 Id) : IRequest<ExamSessionModel?>;
     public sealed record GetExamSessionQuery(Request Request) : IRequest<Response>;
     public sealed record GetExamSessionListProfileQuery(Request Request) : IRequest<Response>;
}
