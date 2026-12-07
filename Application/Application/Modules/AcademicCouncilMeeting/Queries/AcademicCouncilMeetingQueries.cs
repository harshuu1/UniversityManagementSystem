using DTOs.AcademicCouncilMeeting;
using Entities.Models.AcademicCouncilMeeting;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AcademicCouncilMeeting.Queries
{
     public sealed record GetAllAcademicCouncilMeetingsQuery() : IRequest<IEnumerable<AcademicCouncilMeetingModel>>;
     public sealed record GetAcademicCouncilMeetingByIdQuery(Int32 Id) : IRequest<AcademicCouncilMeetingModel?>;
     public sealed record GetAcademicCouncilMeetingQuery(Request Request) : IRequest<Response>;
     public sealed record GetAcademicCouncilMeetingListProfileQuery(Request Request) : IRequest<Response>;
}
