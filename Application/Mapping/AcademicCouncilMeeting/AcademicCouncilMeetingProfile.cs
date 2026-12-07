using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AcademicCouncilMeeting;

namespace Mappings.AcademicCouncilMeeting
{
    public class AcademicCouncilMeetingProfile : Profile
    {
        public AcademicCouncilMeetingProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AcademicCouncilMeeting.CardView.AcademicCouncilMeetingCardViewProfileDTO, AcademicCouncilMeetingModel>()
                .AfterMap<AuditResolver<DTOs.AcademicCouncilMeeting.CardView.AcademicCouncilMeetingCardViewProfileDTO, AcademicCouncilMeetingModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AcademicCouncilMeetingModel, DTOs.AcademicCouncilMeeting.List.AcademicCouncilMeetingListProfileDTO>();

            #endregion
        }
    }
}
