using Application.AuditResolver;
using AutoMapper;
using Entities.Models.LibraryCirculation;

namespace Mappings.LibraryCirculation
{
    public class LibraryCirculationProfile : Profile
    {
        public LibraryCirculationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.LibraryCirculation.CardView.LibraryCirculationCardViewProfileDTO, LibraryCirculationModel>()
                .AfterMap<AuditResolver<DTOs.LibraryCirculation.CardView.LibraryCirculationCardViewProfileDTO, LibraryCirculationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<LibraryCirculationModel, DTOs.LibraryCirculation.List.LibraryCirculationListProfileDTO>();

            #endregion
        }
    }
}
