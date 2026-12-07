using Entities.Models.LibraryCirculation;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.LibraryCirculation.CardView;

namespace Application.Modules.LibraryCirculation.Commands
{
     public sealed record CreateLibraryCirculationCommand(LibraryCirculationModel LibraryCirculation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLibraryCirculationCommand(LibraryCirculationModel LibraryCirculation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteLibraryCirculationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateLibraryCirculationFormCommand(LibraryCirculationCardViewProfileDTO librarycirculation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLibraryCirculationFormCommand(LibraryCirculationCardViewProfileDTO librarycirculation) : IRequest<CreationResponseModel<Int32>>;
}
