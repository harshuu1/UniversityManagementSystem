using DTOs.AdmissionSession;
using Entities.Models.AdmissionSession;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AdmissionSession.Queries
{
     public sealed record GetAllAdmissionSessionsQuery() : IRequest<IEnumerable<AdmissionSessionModel>>;
     public sealed record GetAdmissionSessionByIdQuery(Int32 Id) : IRequest<AdmissionSessionModel?>;
     public sealed record GetAdmissionSessionQuery(Request Request) : IRequest<Response>;
     public sealed record GetAdmissionSessionListProfileQuery(Request Request) : IRequest<Response>;
}
