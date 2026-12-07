using Application.AuditResolver;
using AutoMapper;
using Entities.Models.DisciplinaryCase;

namespace Mappings.DisciplinaryCase
{
    public class DisciplinaryCaseProfile : Profile
    {
        public DisciplinaryCaseProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.DisciplinaryCase.CardView.DisciplinaryCaseCardViewProfileDTO, DisciplinaryCaseModel>()
                .AfterMap<AuditResolver<DTOs.DisciplinaryCase.CardView.DisciplinaryCaseCardViewProfileDTO, DisciplinaryCaseModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<DisciplinaryCaseModel, DTOs.DisciplinaryCase.List.DisciplinaryCaseListProfileDTO>();

            #endregion
        }
    }
}
