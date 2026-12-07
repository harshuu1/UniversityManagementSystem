using MediatR;
using Interfaces;
using Application.Modules.AcademicCouncilMeeting.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class GetAcademicCouncilMeetingListProfileHandler(IAcademicCouncilMeeting context) : IRequestHandler<GetAcademicCouncilMeetingListProfileQuery, Response>
    {
        private readonly IAcademicCouncilMeeting _context = context;

        public async Task<Response> Handle(GetAcademicCouncilMeetingListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicCouncilMeeting_AcademicCouncilMeetingListProfile(request.Request);
            return result;
        }
    }
}
