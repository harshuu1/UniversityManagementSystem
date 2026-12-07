using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ScholarshipAward;

namespace Mappings.ScholarshipAward
{
    public class ScholarshipAwardProfile : Profile
    {
        public ScholarshipAwardProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ScholarshipAward.CardView.ScholarshipAwardCardViewProfileDTO, ScholarshipAwardModel>()
                .AfterMap<AuditResolver<DTOs.ScholarshipAward.CardView.ScholarshipAwardCardViewProfileDTO, ScholarshipAwardModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ScholarshipAwardModel, DTOs.ScholarshipAward.List.ScholarshipAwardListProfileDTO>();

            #endregion
        }
    }
}
