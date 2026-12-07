using Entities.Models.LibraryBookCopy;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.LibraryBookCopy.CardView;

namespace Application.Modules.LibraryBookCopy.Commands
{
     public sealed record CreateLibraryBookCopyCommand(LibraryBookCopyModel LibraryBookCopy) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLibraryBookCopyCommand(LibraryBookCopyModel LibraryBookCopy) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteLibraryBookCopyCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateLibraryBookCopyFormCommand(LibraryBookCopyCardViewProfileDTO librarybookcopy) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLibraryBookCopyFormCommand(LibraryBookCopyCardViewProfileDTO librarybookcopy) : IRequest<CreationResponseModel<Int32>>;
}
