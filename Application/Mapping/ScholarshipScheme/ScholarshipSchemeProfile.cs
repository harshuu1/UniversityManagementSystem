using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ScholarshipScheme;

namespace Mappings.ScholarshipScheme
{
    public class ScholarshipSchemeProfile : Profile
    {
        public ScholarshipSchemeProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ScholarshipScheme.CardView.ScholarshipSchemeCardViewProfileDTO, ScholarshipSchemeModel>()
                .AfterMap<AuditResolver<DTOs.ScholarshipScheme.CardView.ScholarshipSchemeCardViewProfileDTO, ScholarshipSchemeModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ScholarshipSchemeModel, DTOs.ScholarshipScheme.List.ScholarshipSchemeListProfileDTO>();

            #endregion
        }
    }
}
