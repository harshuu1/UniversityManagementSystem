using Application.AuditResolver;
using AutoMapper;
using Entities.Models.StudentProfile;

namespace Mappings.StudentProfile
{
    public class StudentProfileProfile : Profile
    {
        public StudentProfileProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.StudentProfile.CardView.StudentProfileCardViewProfileDTO, StudentProfileModel>()
                .AfterMap<AuditResolver<DTOs.StudentProfile.CardView.StudentProfileCardViewProfileDTO, StudentProfileModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<StudentProfileModel, DTOs.StudentProfile.List.StudentProfileListProfileDTO>();

            #endregion
        }
    }
}
