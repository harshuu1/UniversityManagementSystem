using Application.AuditResolver;
using AutoMapper;
using Entities.Models.College;

namespace Mappings.College
{
    public class CollegeProfile : Profile
    {
        public CollegeProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.College.CardView.CollegeCardViewProfileDTO, CollegeModel>()
                .AfterMap<AuditResolver<DTOs.College.CardView.CollegeCardViewProfileDTO, CollegeModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<CollegeModel, DTOs.College.List.CollegeListProfileDTO>();

            #endregion
        }
    }
}
