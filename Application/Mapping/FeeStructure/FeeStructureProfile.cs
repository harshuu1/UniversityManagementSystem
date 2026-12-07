using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FeeStructure;

namespace Mappings.FeeStructure
{
    public class FeeStructureProfile : Profile
    {
        public FeeStructureProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FeeStructure.CardView.FeeStructureCardViewProfileDTO, FeeStructureModel>()
                .AfterMap<AuditResolver<DTOs.FeeStructure.CardView.FeeStructureCardViewProfileDTO, FeeStructureModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FeeStructureModel, DTOs.FeeStructure.List.FeeStructureListProfileDTO>();

            #endregion
        }
    }
}
