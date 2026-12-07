using MediatR;
using Interfaces;
using DTOs.AcademicCouncilMeeting;
using Application.Modules.AcademicCouncilMeeting.Queries;
using Entities.Models.AcademicCouncilMeeting;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class GetAcademicCouncilMeetingByIdHandler(IAcademicCouncilMeeting context, IFieldPermission fieldPermission) : IRequestHandler<GetAcademicCouncilMeetingByIdQuery, AcademicCouncilMeetingModel?>
    {
        private readonly IAcademicCouncilMeeting _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AcademicCouncilMeetingModel?> Handle(GetAcademicCouncilMeetingByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAcademicCouncilMeetingById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AcademicCouncilMeeting");
            return item;
        }
    }
}
