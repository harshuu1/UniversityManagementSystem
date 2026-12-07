using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FacultyMember;

namespace Mappings.FacultyMember
{
    public class FacultyMemberProfile : Profile
    {
        public FacultyMemberProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FacultyMember.CardView.FacultyMemberCardViewProfileDTO, FacultyMemberModel>()
                .AfterMap<AuditResolver<DTOs.FacultyMember.CardView.FacultyMemberCardViewProfileDTO, FacultyMemberModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FacultyMemberModel, DTOs.FacultyMember.List.FacultyMemberListProfileDTO>();

            #endregion
        }
    }
}
