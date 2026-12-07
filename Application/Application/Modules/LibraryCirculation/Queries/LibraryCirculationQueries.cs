using Entities.Models.LibraryBookCopy;
using DTOs.LibraryCirculation;
using Entities.Models.LibraryCirculation;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.LibraryCirculation.Queries
{
     public sealed record GetAllLibraryCirculationsQuery() : IRequest<IEnumerable<LibraryCirculationModel>>;
     public sealed record GetLibraryCirculationByIdQuery(Int32 Id) : IRequest<LibraryCirculationModel?>;
     public sealed record GetLibraryCirculationQuery(Request Request) : IRequest<Response>;
     public sealed record GetLibraryBookCopyByLibraryBookIdQuery(Int32 Id) : IRequest<IEnumerable<LibraryBookCopyModel>>;
     public sealed record GetLibraryCirculationListProfileQuery(Request Request) : IRequest<Response>;
}
