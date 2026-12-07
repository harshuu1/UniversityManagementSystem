using Application.AuditResolver;
using AutoMapper;
using Entities.Models.LibraryBook;

namespace Mappings.LibraryBook
{
    public class LibraryBookProfile : Profile
    {
        public LibraryBookProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.LibraryBook.CardView.LibraryBookCardViewProfileDTO, LibraryBookModel>()
                .AfterMap<AuditResolver<DTOs.LibraryBook.CardView.LibraryBookCardViewProfileDTO, LibraryBookModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<LibraryBookModel, DTOs.LibraryBook.List.LibraryBookListProfileDTO>();

            #endregion
        }
    }
}
