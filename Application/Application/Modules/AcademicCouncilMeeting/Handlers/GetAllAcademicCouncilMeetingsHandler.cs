using MediatR;
using Interfaces;
using Entities.Models.AcademicCouncilMeeting;
using Application.Modules.AcademicCouncilMeeting.Queries;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class GetAllAcademicCouncilMeetingsHandler(IAcademicCouncilMeeting context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAcademicCouncilMeetingsQuery, IEnumerable<AcademicCouncilMeetingModel>>
    {
        private readonly IAcademicCouncilMeeting _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AcademicCouncilMeetingModel>> Handle(GetAllAcademicCouncilMeetingsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAcademicCouncilMeeting()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AcademicCouncilMeeting");
            return items;
        }
    }
}
