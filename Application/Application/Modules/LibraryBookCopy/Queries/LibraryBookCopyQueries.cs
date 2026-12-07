using DTOs.LibraryBookCopy;
using Entities.Models.LibraryBookCopy;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.LibraryBookCopy.Queries
{
     public sealed record GetAllLibraryBookCopysQuery() : IRequest<IEnumerable<LibraryBookCopyModel>>;
     public sealed record GetLibraryBookCopyByIdQuery(Int32 Id) : IRequest<LibraryBookCopyModel?>;
     public sealed record GetLibraryBookCopyQuery(Request Request) : IRequest<Response>;
     public sealed record GetLibraryBookCopyListProfileQuery(Request Request) : IRequest<Response>;
}
