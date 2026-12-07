using Application.AuditResolver;
using AutoMapper;
using Entities.Models.LibraryBookCopy;

namespace Mappings.LibraryBookCopy
{
    public class LibraryBookCopyProfile : Profile
    {
        public LibraryBookCopyProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.LibraryBookCopy.CardView.LibraryBookCopyCardViewProfileDTO, LibraryBookCopyModel>()
                .AfterMap<AuditResolver<DTOs.LibraryBookCopy.CardView.LibraryBookCopyCardViewProfileDTO, LibraryBookCopyModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<LibraryBookCopyModel, DTOs.LibraryBookCopy.List.LibraryBookCopyListProfileDTO>();

            #endregion
        }
    }
}
