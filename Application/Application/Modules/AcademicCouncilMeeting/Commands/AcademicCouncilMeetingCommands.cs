using Entities.Models.AcademicCouncilMeeting;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AcademicCouncilMeeting.CardView;

namespace Application.Modules.AcademicCouncilMeeting.Commands
{
     public sealed record CreateAcademicCouncilMeetingCommand(AcademicCouncilMeetingModel AcademicCouncilMeeting) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicCouncilMeetingCommand(AcademicCouncilMeetingModel AcademicCouncilMeeting) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAcademicCouncilMeetingCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAcademicCouncilMeetingFormCommand(AcademicCouncilMeetingCardViewProfileDTO academiccouncilmeeting) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicCouncilMeetingFormCommand(AcademicCouncilMeetingCardViewProfileDTO academiccouncilmeeting) : IRequest<CreationResponseModel<Int32>>;
}
