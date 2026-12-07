using Entities.Models.LibraryBook;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.LibraryBook.CardView;

namespace Application.Modules.LibraryBook.Commands
{
     public sealed record CreateLibraryBookCommand(LibraryBookModel LibraryBook) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLibraryBookCommand(LibraryBookModel LibraryBook) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteLibraryBookCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateLibraryBookFormCommand(LibraryBookCardViewProfileDTO librarybook) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLibraryBookFormCommand(LibraryBookCardViewProfileDTO librarybook) : IRequest<CreationResponseModel<Int32>>;
}
