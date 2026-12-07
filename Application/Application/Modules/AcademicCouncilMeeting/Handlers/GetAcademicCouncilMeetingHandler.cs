using MediatR;
using Interfaces;
using Application.Modules.AcademicCouncilMeeting.Queries;
using Entities.Models.Response;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class GetAcademicCouncilMeetingHandler(IAcademicCouncilMeeting context) : IRequestHandler<GetAcademicCouncilMeetingQuery, Response>
    {
        private readonly IAcademicCouncilMeeting _context = context;

        public async Task<Response> Handle(GetAcademicCouncilMeetingQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAcademicCouncilMeeting(request.Request);
            return result;
        }
    }
}
