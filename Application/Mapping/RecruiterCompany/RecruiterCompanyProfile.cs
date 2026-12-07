using Application.AuditResolver;
using AutoMapper;
using Entities.Models.RecruiterCompany;

namespace Mappings.RecruiterCompany
{
    public class RecruiterCompanyProfile : Profile
    {
        public RecruiterCompanyProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.RecruiterCompany.CardView.RecruiterCompanyCardViewProfileDTO, RecruiterCompanyModel>()
                .AfterMap<AuditResolver<DTOs.RecruiterCompany.CardView.RecruiterCompanyCardViewProfileDTO, RecruiterCompanyModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<RecruiterCompanyModel, DTOs.RecruiterCompany.List.RecruiterCompanyListProfileDTO>();

            #endregion
        }
    }
}
