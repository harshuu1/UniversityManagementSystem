using DTOs.LibraryBook;
using Entities.Models.LibraryBook;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.LibraryBook.Queries
{
     public sealed record GetAllLibraryBooksQuery() : IRequest<IEnumerable<LibraryBookModel>>;
     public sealed record GetLibraryBookByIdQuery(Int32 Id) : IRequest<LibraryBookModel?>;
     public sealed record GetLibraryBookQuery(Request Request) : IRequest<Response>;
     public sealed record GetLibraryBookListProfileQuery(Request Request) : IRequest<Response>;
}
