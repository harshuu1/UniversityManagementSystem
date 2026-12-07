using Application.AuditResolver;
using AutoMapper;
using Entities.Models.IqacCriterion;

namespace Mappings.IqacCriterion
{
    public class IqacCriterionProfile : Profile
    {
        public IqacCriterionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.IqacCriterion.CardView.IqacCriterionCardViewProfileDTO, IqacCriterionModel>()
                .AfterMap<AuditResolver<DTOs.IqacCriterion.CardView.IqacCriterionCardViewProfileDTO, IqacCriterionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<IqacCriterionModel, DTOs.IqacCriterion.List.IqacCriterionListProfileDTO>();

            #endregion
        }
    }
}
