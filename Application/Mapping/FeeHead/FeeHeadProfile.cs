using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FeeHead;

namespace Mappings.FeeHead
{
    public class FeeHeadProfile : Profile
    {
        public FeeHeadProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FeeHead.CardView.FeeHeadCardViewProfileDTO, FeeHeadModel>()
                .AfterMap<AuditResolver<DTOs.FeeHead.CardView.FeeHeadCardViewProfileDTO, FeeHeadModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FeeHeadModel, DTOs.FeeHead.List.FeeHeadListProfileDTO>();

            #endregion
        }
    }
}
