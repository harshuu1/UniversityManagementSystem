using DTOs.AcademicSession;
using Entities.Models.AcademicSession;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AcademicSession.Queries
{
     public sealed record GetAllAcademicSessionsQuery() : IRequest<IEnumerable<AcademicSessionModel>>;
     public sealed record GetAcademicSessionByIdQuery(Int32 Id) : IRequest<AcademicSessionModel?>;
     public sealed record GetAcademicSessionQuery(Request Request) : IRequest<Response>;
     public sealed record GetAcademicSessionListProfileQuery(Request Request) : IRequest<Response>;
}
